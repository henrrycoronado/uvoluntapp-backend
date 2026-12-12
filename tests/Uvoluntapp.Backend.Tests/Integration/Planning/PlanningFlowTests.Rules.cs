using System;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Uvoluntapp.Backend.Domain.Entities.Accounts;
using Uvoluntapp.Backend.Domain.Utils.Enums;
using Xunit;

namespace Uvoluntapp.Backend.Tests.Integration.Planning;

/// <summary>Criterios de aceptación de M2 que no cubren los flujos generales (PUCB-254).</summary>
public sealed partial class PlanningFlowTests
{
    [Fact]
    [Trait("HU", "HU-M2-02")]
    [Trait("HU", "HU-M2-04")]
    public async Task ProgramAndPeriodAreImmutableAndTerminalActivitiesAreNotEdited()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var programId = await CreateProgramAsync(admin, activate: true);
        var otherProgramId = await CreateProgramAsync(admin, activate: true);
        var leader = await ClientAsync(AssignedRole.PROGRAM_LEADER, RoleScope.PROGRAM, programId);
        var period = await PeriodAsync();
        var activityId = await CreateActivityAsync(leader, programId, period, HttpStatusCode.Created);
        var path = $"/api/v1/activities/{activityId}";

        // En borrador se edita y queda el autor del cambio.
        var edited = await Json(await leader.Http.PatchAsJsonAsync(path, ActivityBody(programId, period, location: "Aula 7")), HttpStatusCode.OK);
        Assert.Equal("Aula 7", edited.GetProperty("location").GetString());

        // El programa y el periodo no cambian después de crear la actividad.
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.Http.PatchAsJsonAsync(path, ActivityBody(otherProgramId, period))).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.Http.PatchAsJsonAsync(path, ActivityBody(programId, Guid.NewGuid()))).StatusCode);

        // Publicada, el horario solo cambia por reprogramación.
        (await leader.Http.PostAsync(path + "/publish", null)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PatchAsJsonAsync(path, ActivityBody(programId, period, location: "Aula 7", startsInHours: 30))).StatusCode);

        // Cancelada, no admite cambios, pero no se borra: sigue visible en el catálogo como CANCELLED.
        (await leader.Http.PostAsJsonAsync(path + "/cancel", new { reason = "Feriado" })).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PatchAsJsonAsync(path, ActivityBody(programId, period, location: "Aula 9"))).StatusCode);
        using var anonymous = fixture.Client();
        var shown = await Json(await anonymous.GetAsync($"/api/v1/catalog/activities/{activityId}"), HttpStatusCode.OK);
        Assert.Equal("CANCELLED", shown.GetProperty("status").GetString());

        await using var db = fixture.Context();
        var stored = await db.Activities.SingleAsync(a => a.Id == activityId);
        Assert.Equal(programId, stored.ProgramId);
        Assert.Equal(period, stored.AcademicPeriodId);
        Assert.Equal("Aula 7", stored.Location);
        Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "ACTIVITY_UPDATED" && e.ResourceId == activityId && e.ActorId == leader.UserId));
    }

    [Fact]
    [Trait("HU", "HU-M2-06")]
    public async Task InvalidTransitionsAreRejectedAuditedAndLeaveTheStateUntouched()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var programId = await CreateProgramAsync(admin, activate: true);
        var leader = await ClientAsync(AssignedRole.PROGRAM_LEADER, RoleScope.PROGRAM, programId);
        var volunteer = await ClientAsync(null, RoleScope.GLOBAL, null);
        var period = await PeriodAsync();
        var activityId = await CreateActivityAsync(leader, programId, period, HttpStatusCode.Created);
        var path = $"/api/v1/activities/{activityId}";
        using var anonymous = fixture.Client();

        // Un borrador no se finaliza ni aparece en el catálogo.
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PostAsync(path + "/finish", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await anonymous.GetAsync($"/api/v1/catalog/activities/{activityId}")).StatusCode);

        (await leader.Http.PostAsync(path + "/publish", null)).EnsureSuccessStatusCode();

        // Publicar dos veces, finalizar antes de iniciar, descartar lo publicado o cancelar sin motivo: rechazado.
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PostAsync(path + "/publish", null)).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.PostAsync(path + "/finish", null)).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await leader.Http.DeleteAsync(path + "/discard")).StatusCode);
        Assert.NotEqual(HttpStatusCode.OK, (await leader.Http.PostAsJsonAsync(path + "/cancel", new { reason = " " })).StatusCode);

        // Un voluntario no cambia estados.
        Assert.Equal(HttpStatusCode.Forbidden, (await volunteer.Http.PostAsJsonAsync(path + "/cancel", new { reason = "No" })).StatusCode);

        var current = await Json(await leader.Http.GetAsync(path), HttpStatusCode.OK);
        Assert.Equal("PUBLISHED", current.GetProperty("status").GetString());

        await using var db = fixture.Context();
        var rejections = await db.AuditEvents.CountAsync(e => e.Action == "PLANNING_OPERATION_REJECTED" && e.ResourceId == activityId);
        Assert.True(rejections >= 5, $"Rechazos auditados: {rejections}");
        Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "PLANNING_OPERATION_REJECTED" && e.ResourceId == activityId && e.ActorId == volunteer.UserId));
    }

    [Fact]
    [Trait("HU", "HU-M2-06")]
    public async Task DiscardIsALogicalDeleteOnlyForDrafts()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var programId = await CreateProgramAsync(admin, activate: true);
        var leader = await ClientAsync(AssignedRole.PROGRAM_LEADER, RoleScope.PROGRAM, programId);
        var period = await PeriodAsync();
        var draftId = await CreateActivityAsync(leader, programId, period, HttpStatusCode.Created);
        var path = $"/api/v1/activities/{draftId}";

        Assert.Equal(HttpStatusCode.NoContent, (await leader.Http.DeleteAsync(path + "/discard")).StatusCode);

        // Desaparece para el líder y de los listados; ADMIN conserva el registro (baja lógica) y no se puede editar.
        Assert.Equal(HttpStatusCode.NotFound, (await leader.Http.GetAsync(path)).StatusCode);
        Assert.DoesNotContain(draftId, await Ids(admin.Http, $"/api/v1/activities?programId={programId}&pageSize=100"));
        Assert.Equal(HttpStatusCode.OK, (await admin.Http.GetAsync(path)).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.Http.PatchAsJsonAsync(path, ActivityBody(programId, period))).StatusCode);

        await using var db = fixture.Context();
        Assert.NotNull((await db.Activities.SingleAsync(a => a.Id == draftId)).DeletedAt);
        Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "ACTIVITY_DISCARDED" && e.ResourceId == draftId && e.ActorId == leader.UserId));
    }

    [Fact]
    [Trait("HU", "HU-M2-08")]
    [Trait("HU", "HU-M2-02")]
    public async Task CatalogFiltersByProgramPeriodStatusAndDateAndNeverShowsDrafts()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var programId = await CreateProgramAsync(admin, activate: true);
        var period = await PeriodAsync();
        var soon = await CreateActivityAsync(admin, programId, period, HttpStatusCode.Created, startsInHours: 24);
        var later = await CreateActivityAsync(admin, programId, period, HttpStatusCode.Created, startsInHours: 120);
        var cancelled = await CreateActivityAsync(admin, programId, period, HttpStatusCode.Created, startsInHours: 48);
        var draft = await CreateActivityAsync(admin, programId, period, HttpStatusCode.Created, startsInHours: 24);
        foreach (var id in new[] { soon, later, cancelled })
        {
            (await admin.Http.PostAsync($"/api/v1/activities/{id}/publish", null)).EnsureSuccessStatusCode();
        }

        (await admin.Http.PostAsJsonAsync($"/api/v1/activities/{cancelled}/cancel", new { reason = "Lluvia" })).EnsureSuccessStatusCode();
        using var anonymous = fixture.Client();
        var baseQuery = $"/api/v1/catalog/activities?programId={programId}&pageSize=100";

        var all = await Ids(anonymous, baseQuery);
        Assert.Equal(new[] { soon, later, cancelled }.OrderBy(x => x), all.OrderBy(x => x));
        Assert.DoesNotContain(draft, all);

        Assert.Equal(new[] { cancelled }, await Ids(anonymous, baseQuery + "&status=CANCELLED"));
        Assert.Empty(await Ids(anonymous, baseQuery + "&status=DRAFT"));
        Assert.Equal(all.OrderBy(x => x), (await Ids(anonymous, baseQuery + $"&periodId={period}")).OrderBy(x => x));
        Assert.Empty(await Ids(anonymous, baseQuery + $"&periodId={Guid.NewGuid()}"));

        var from = DateTime.UtcNow.AddHours(72).ToString("O");
        Assert.Equal(new[] { later }, await Ids(anonymous, baseQuery + $"&fromDate={Uri.EscapeDataString(from)}"));

        // Un identificador inventado o un borrador no devuelven nada.
        Assert.Equal(HttpStatusCode.NotFound, (await anonymous.GetAsync($"/api/v1/catalog/activities/{Guid.NewGuid()}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await anonymous.GetAsync($"/api/v1/catalog/activities/{draft}")).StatusCode);
    }

    [Fact]
    [Trait("HU", "HU-M2-11")]
    public async Task InactiveProgramsLeaveTheCatalogAndLiveActivitiesBlockArchiving()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var programId = await CreateProgramAsync(admin, activate: true);
        using var anonymous = fixture.Client();

        Assert.Contains(programId, await Ids(anonymous, "/api/v1/catalog/programs?pageSize=100"));
        (await admin.Http.PostAsync($"/api/v1/programs/{programId}/deactivate", null)).EnsureSuccessStatusCode();
        Assert.DoesNotContain(programId, await Ids(anonymous, "/api/v1/catalog/programs?pageSize=100"));
        (await admin.Http.PostAsync($"/api/v1/programs/{programId}/activate", null)).EnsureSuccessStatusCode();
        Assert.Contains(programId, await Ids(anonymous, "/api/v1/catalog/programs?pageSize=100"));

        var activityId = await CreateActivityAsync(admin, programId, await PeriodAsync(), HttpStatusCode.Created);
        (await admin.Http.PostAsync($"/api/v1/activities/{activityId}/publish", null)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Conflict, (await admin.Http.PostAsJsonAsync($"/api/v1/programs/{programId}/archive", new { reason = "Cierre" })).StatusCode);

        await using var db = fixture.Context();
        var program = await db.Programs.SingleAsync(p => p.Id == programId);
        Assert.False(program.IsArchived);
    }

    [Fact]
    [Trait("HU", "HU-M2-12")]
    [Trait("HU", "HU-M1-04")]
    public async Task IndependentActivitiesNeedAnExplicitActivityAssignment()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var programId = await CreateProgramAsync(admin, activate: true);
        var programLeader = await ClientAsync(AssignedRole.PROGRAM_LEADER, RoleScope.PROGRAM, programId);
        var person = await ClientAsync(null, RoleScope.GLOBAL, null);
        var period = await PeriodAsync();
        var freeId = await CreateActivityAsync(admin, null, period, HttpStatusCode.Created);
        var path = $"/api/v1/activities/{freeId}";
        var edit = ActivityBody(null, period, location: "Patio central");

        // Liderar un programa no da acceso a una actividad independiente.
        Assert.NotEqual(HttpStatusCode.OK, (await programLeader.Http.PatchAsJsonAsync(path, edit)).StatusCode);
        Assert.NotEqual(HttpStatusCode.OK, (await person.Http.PatchAsJsonAsync(path, edit)).StatusCode);

        var grant = new { userId = person.UserId, role = "PROGRAM_LEADER", scope = "ACTIVITY", scopeId = freeId };
        Assert.Equal(HttpStatusCode.Forbidden, (await programLeader.Http.PostAsJsonAsync("/api/v1/role-assignments", grant)).StatusCode);
        Assert.True((await admin.Http.PostAsJsonAsync("/api/v1/role-assignments", grant)).IsSuccessStatusCode);
        var managed = await Json(await person.Http.PatchAsJsonAsync(path, edit), HttpStatusCode.OK);
        Assert.True(managed.GetProperty("canManage").GetBoolean());

        // La revocación tiene efecto inmediato.
        await using (var db = fixture.Context())
        {
            var assignment = await db.RoleAssignments.SingleAsync(r => r.UserId == person.UserId && r.ScopeId == freeId);
            (await admin.Http.PostAsync($"/api/v1/role-assignments/{assignment.Id}/revoke", null)).EnsureSuccessStatusCode();
        }

        Assert.NotEqual(HttpStatusCode.OK, (await person.Http.PatchAsJsonAsync(path, edit)).StatusCode);
    }

    [Fact]
    [Trait("HU", "HU-M2-10")]
    public async Task EndBeforeStartIsRejectedWithoutAPartialRecord()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var title = "Inconsistente " + Guid.NewGuid().ToString("N")[..6];
        var start = DateTime.UtcNow.AddHours(24);
        var body = new { periodId = await PeriodAsync(), title, modality = "IN_PERSON", location = "Aula 1", startsAt = start, endsAt = start.AddHours(-1), requiresRegistration = false };

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.Http.PostAsJsonAsync("/api/v1/activities", body)).StatusCode);
        await using var db = fixture.Context();
        Assert.False(await db.Activities.AnyAsync(a => a.Title == title));
    }

    [Fact]
    [Trait("HU", "HU-M2-14")]
    public async Task OnlyAdminsChangeOrCloseThePeriod()
    {
        var admin = await ClientAsync(AssignedRole.ADMIN, RoleScope.GLOBAL, null);
        var programId = await CreateProgramAsync(admin, activate: true);
        var leader = await ClientAsync(AssignedRole.PROGRAM_LEADER, RoleScope.PROGRAM, programId);
        var period = await PeriodAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await leader.Http.PutAsJsonAsync($"/api/v1/academic-periods/{period}", new { label = "Otro", endDate = (string?)null })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await leader.Http.PostAsJsonAsync($"/api/v1/academic-periods/{period}/close", new { successorLabel = "Siguiente" })).StatusCode);

        await using var db = fixture.Context();
        Assert.Equal(period, (await db.AcademicPeriods.SingleAsync(p => p.IsActive)).Id);
    }

    private static async Task<Guid[]> Ids(System.Net.Http.HttpClient client, string url)
    {
        var page = await Json(await client.GetAsync(url), HttpStatusCode.OK);
        return page.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("id").GetGuid()).ToArray();
    }
}
