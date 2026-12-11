using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Uvoluntapp.Backend.Application.Services.Activities;
using Uvoluntapp.Backend.Domain.Entities.Accounts;
using Uvoluntapp.Backend.Domain.Utils.Enums;
using Xunit;

namespace Uvoluntapp.Backend.Tests.Integration.Planning;

/// <summary>Criterios de M2-04, 05, 07 y 10 que no cubren los flujos generales.</summary>
public sealed partial class PlanningFlowTests
{
    [Fact]
    [Trait("HU", "HU-M2-05")]
    public async Task ParticipationRulesSeparateSimpleFromSignupActivities()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var period = await PeriodAsync();

        // SIMPLE: sin inscripción no hay grupos, cupos ni varios turnos; los requisitos vacíos se muestran como "Ninguna".
        var simple = await Json(await admin.Http.PostAsJsonAsync("/api/v1/activities", ActivityBody(null, period)), HttpStatusCode.Created);
        Assert.Equal("Ninguna", simple.GetProperty("participationConditions").GetString());
        Assert.False(simple.GetProperty("requiresRegistration").GetBoolean());
        var simplePath = $"/api/v1/activities/{simple.GetProperty("id").GetGuid()}/participation";
        var start = simple.GetProperty("startsAt").GetDateTime();
        var group = new[] { new { name = "A", startsAt = start, endsAt = start.AddMinutes(30), capacity = 5 } };
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.Http.PutAsJsonAsync(simplePath, new { allowMultipleGroups = false, groups = group })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.Http.PutAsJsonAsync(simplePath, new { allowMultipleGroups = true, groups = Array.Empty<object>() })).StatusCode);

        // Con grupos el cupo es de cada grupo: no convive con un cupo de la actividad.
        var withCapacity = await Json(await admin.Http.PostAsJsonAsync("/api/v1/activities", ActivityBody(null, period, capacity: 10, requiresRegistration: true)), HttpStatusCode.Created);
        var capacityPath = $"/api/v1/activities/{withCapacity.GetProperty("id").GetGuid()}/participation";
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.Http.PutAsJsonAsync(capacityPath, new { allowMultipleGroups = false, groups = group })).StatusCode);

        // Con inscripción y sin cupo propio se configuran grupos; configurar no inscribe a nadie.
        var signup = await Json(await admin.Http.PostAsJsonAsync("/api/v1/activities", ActivityBody(null, period, requiresRegistration: true)), HttpStatusCode.Created);
        var signupId = signup.GetProperty("id").GetGuid();
        var signupStart = signup.GetProperty("startsAt").GetDateTime();
        var groups = new[] { new { name = "Mañana", startsAt = signupStart, endsAt = signupStart.AddMinutes(45), capacity = 3 } };
        var configured = await Json(await admin.Http.PutAsJsonAsync($"/api/v1/activities/{signupId}/participation", new { allowMultipleGroups = false, groups }), HttpStatusCode.OK);
        Assert.Equal(3, Assert.Single(configured.GetProperty("participation").GetProperty("groups").EnumerateArray()).GetProperty("capacity").GetInt32());
        await using (var db = fixture.Context())
        {
            Assert.False(await db.Enrollments.AnyAsync(e => e.ActivityId == signupId));
        }

        // Un grupo fuera del horario de la actividad se rechaza, y tras publicar ya no se configura.
        var outside = new[] { new { name = "Tarde", startsAt = signupStart.AddHours(5), endsAt = signupStart.AddHours(6), capacity = 3 } };
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.Http.PutAsJsonAsync($"/api/v1/activities/{signupId}/participation", new { allowMultipleGroups = false, groups = outside })).StatusCode);
        (await admin.Http.PostAsync($"/api/v1/activities/{signupId}/publish", null)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.Http.PutAsJsonAsync($"/api/v1/activities/{signupId}/participation", new { allowMultipleGroups = false, groups })).StatusCode);
    }

    [Fact]
    [Trait("HU", "HU-M2-07")]
    public async Task RescheduleOnlyAppliesToOwnPublishedActivitiesAndKeepsTheHistory()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var programId = await CreateProgramAsync(admin, activate: true);
        var otherProgramId = await CreateProgramAsync(admin, activate: true);
        var leader = await ClientAsync(AssignedRole.PROGRAM_LEADER, RoleScope.PROGRAM, programId);
        var outsider = await ClientAsync(AssignedRole.PROGRAM_LEADER, RoleScope.PROGRAM, otherProgramId);
        var period = await PeriodAsync();
        var newStart = DateTime.UtcNow.AddHours(72);
        object Move(string reason) => new { reason, newStartsAt = newStart, newEndsAt = newStart.AddHours(2) };

        // Un borrador no se reprograma: se edita.
        var draft = await CreateActivityAsync(leader, programId, period, HttpStatusCode.Created);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PostAsJsonAsync($"/api/v1/activities/{draft}/reschedules", Move("Cambio"))).StatusCode);

        // Publicada: exige motivo y horario válido, y solo la reprograma su responsable.
        var published = await CreateActivityAsync(leader, programId, period, HttpStatusCode.Created);
        var path = $"/api/v1/activities/{published}";
        (await leader.Http.PostAsync(path + "/publish", null)).EnsureSuccessStatusCode();
        var before = await Json(await leader.Http.GetAsync(path), HttpStatusCode.OK);
        // Sin motivo lo rechaza la validación del cuerpo (400).
        Assert.Equal(HttpStatusCode.BadRequest, (await leader.Http.PostAsJsonAsync(path + "/reschedules", Move(" "))).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PostAsJsonAsync(path + "/reschedules", new { reason = "Pasado", newStartsAt = DateTime.UtcNow.AddHours(-3), newEndsAt = DateTime.UtcNow.AddHours(-2) })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.Http.PostAsJsonAsync(path + "/reschedules", Move("Ajeno"))).StatusCode);

        var moved = await Json(await leader.Http.PostAsJsonAsync(path + "/reschedules", Move("Lluvia")), HttpStatusCode.OK);
        var record = moved.GetProperty("reschedule");
        Assert.Equal("Lluvia", record.GetProperty("reason").GetString());
        Assert.Equal(leader.UserId, record.GetProperty("rescheduledBy").GetGuid());
        Assert.Equal(before.GetProperty("startsAt").GetDateTime(), record.GetProperty("previousStartsAt").GetDateTime(), TimeSpan.FromSeconds(1));
        Assert.Equal(newStart, record.GetProperty("newStartsAt").GetDateTime().ToUniversalTime(), TimeSpan.FromSeconds(1));
        Assert.Equal(newStart, moved.GetProperty("activity").GetProperty("startsAt").GetDateTime().ToUniversalTime(), TimeSpan.FromSeconds(1));
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.Http.GetAsync(path + "/reschedules")).StatusCode);
        await using (var db = fixture.Context())
        {
            Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "ACTIVITY_RESCHEDULED" && e.ResourceId == published && e.ActorId == leader.UserId));
        }

        // En ejecución, finalizada o cancelada ya no se reprograma.
        var running = await CreateActivityAsync(leader, programId, period, HttpStatusCode.Created, startsInHours: -1);
        (await leader.Http.PostAsync($"/api/v1/activities/{running}/publish", null)).EnsureSuccessStatusCode();
        using (var scope = fixture.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<ActivityStarter>().StartDueAsync(DateTime.UtcNow);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PostAsJsonAsync($"/api/v1/activities/{running}/reschedules", Move("Tarde"))).StatusCode);
        (await leader.Http.PostAsync($"/api/v1/activities/{running}/finish", null)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PostAsJsonAsync($"/api/v1/activities/{running}/reschedules", Move("Tarde"))).StatusCode);
        (await leader.Http.PostAsJsonAsync(path + "/cancel", new { reason = "Suspendida" })).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PostAsJsonAsync(path + "/reschedules", Move("Otra vez"))).StatusCode);
        var history = await Json(await leader.Http.GetAsync(path + "/reschedules"), HttpStatusCode.OK);
        Assert.Single(history.EnumerateArray());
    }

    [Fact]
    [Trait("HU", "HU-M2-10")]
    public async Task OverlapWarningsUseBoliviaTimeDoNotBlockAndDoNotTouchOtherActivities()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var programId = await CreateProgramAsync(admin, activate: true);
        var otherProgramId = await CreateProgramAsync(admin, activate: true);
        var leader = await ClientAsync(AssignedRole.PROGRAM_LEADER, RoleScope.PROGRAM, programId);
        var otherLeader = await ClientAsync(AssignedRole.PROGRAM_LEADER, RoleScope.PROGRAM, otherProgramId);
        var period = await PeriodAsync();
        var place = $"Sala {Guid.NewGuid():N}"[..14];

        // Actividad publicada de otro programa en el mismo lugar.
        var foreign = await CreateActivityAsync(otherLeader, otherProgramId, period, HttpStatusCode.Created, location: place, startsInHours: 120);
        (await otherLeader.Http.PostAsync($"/api/v1/activities/{foreign}/publish", null)).EnsureSuccessStatusCode();
        var foreignBefore = await Json(await otherLeader.Http.GetAsync($"/api/v1/activities/{foreign}"), HttpStatusCode.OK);

        var start = foreignBefore.GetProperty("startsAt").GetDateTime().ToUniversalTime().AddMinutes(30);
        var check = await Json(
            await leader.Http.PostAsJsonAsync("/api/v1/activities/check-conflicts", new { programId, startsAt = start, endsAt = start.AddHours(1), location = place }),
            HttpStatusCode.OK);
        Assert.True(check.GetProperty("hasConflicts").GetBoolean());
        var warning = Assert.Single(check.GetProperty("conflicts").EnumerateArray());

        // Solo choca el lugar: el otro líder no es responsable aquí, y no se identifica a nadie.
        Assert.Equal("LOCATION_OVERLAP", warning.GetProperty("type").GetString());
        var message = warning.GetProperty("message").GetString()!;
        var boliviaStart = foreignBefore.GetProperty("startsAt").GetDateTime().ToUniversalTime().AddHours(-4);
        Assert.Contains(boliviaStart.ToString("dd/MM/yyyy HH:mm"), message);
        Assert.Contains("hora de Bolivia", message);
        Assert.DoesNotContain(otherLeader.UserId.ToString(), warning.GetRawText());
        Assert.DoesNotContain("Persona", message);

        // La advertencia no bloquea la creación ni cambia el horario ajeno.
        var created = await CreateActivityAsync(leader, programId, period, HttpStatusCode.Created, location: place, startsInHours: 120);
        Assert.NotEqual(Guid.Empty, created);
        var foreignAfter = await Json(await otherLeader.Http.GetAsync($"/api/v1/activities/{foreign}"), HttpStatusCode.OK);
        Assert.Equal(foreignBefore.GetProperty("startsAt").GetDateTime(), foreignAfter.GetProperty("startsAt").GetDateTime());
        Assert.Equal(foreignBefore.GetProperty("endsAt").GetDateTime(), foreignAfter.GetProperty("endsAt").GetDateTime());

        // Revisar conflictos de otro programa no está permitido, y un fin anterior al inicio se rechaza.
        Assert.Equal(HttpStatusCode.Forbidden, (await leader.Http.PostAsJsonAsync("/api/v1/activities/check-conflicts", new { programId = otherProgramId, startsAt = start, endsAt = start.AddHours(1), location = place })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PostAsJsonAsync("/api/v1/activities/check-conflicts", new { programId, startsAt = start, endsAt = start.AddHours(-1), location = place })).StatusCode);
    }

    [Fact]
    [Trait("HU", "HU-M2-04")]
    public async Task ActivityImageChangesOnlyWhileTheActivityIsEditable()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var programId = await CreateProgramAsync(admin, activate: true);
        var leader = await ClientAsync(AssignedRole.PROGRAM_LEADER, RoleScope.PROGRAM, programId);
        var volunteer = await ClientAsync(null, RoleScope.GLOBAL, null);
        var activityId = await CreateActivityAsync(leader, programId, await PeriodAsync(), HttpStatusCode.Created);
        var image = $"/api/v1/activities/{activityId}/image";

        Assert.Equal(HttpStatusCode.Forbidden, (await volunteer.Http.PutAsync(image, Png())).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await leader.Http.PutAsync(image, Png())).StatusCode);
        var withImage = await Json(await leader.Http.GetAsync($"/api/v1/activities/{activityId}"), HttpStatusCode.OK);
        Assert.True(withImage.GetProperty("imagePresent").GetBoolean());

        (await leader.Http.PostAsJsonAsync($"/api/v1/activities/{activityId}/cancel", new { reason = "Sin sede" })).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PutAsync(image, Png())).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.DeleteAsync(image)).StatusCode);
        var cancelled = await Json(await leader.Http.GetAsync($"/api/v1/activities/{activityId}"), HttpStatusCode.OK);
        Assert.True(cancelled.GetProperty("imagePresent").GetBoolean());
    }

    private static MultipartFormDataContent Png()
    {
        using var bitmap = new SkiaSharp.SKBitmap(20, 10);
        using var encoded = bitmap.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
        var content = new ByteArrayContent(encoded.ToArray());
        content.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        return new MultipartFormDataContent { { content, "file", "imagen.png" } };
    }
}
