using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Uvoluntapp.Backend.Application.DTOs.Accounts;
using Uvoluntapp.Backend.Domain.Entities.Accounts;
using Uvoluntapp.Backend.Domain.Utils.Enums;
using Uvoluntapp.Backend.Infrastructure.Identity;
using Uvoluntapp.Backend.Tests.Integration.Accounts;
using Xunit;

namespace Uvoluntapp.Backend.Tests.Integration.Planning;

/// <summary>Cierre y sucesión del periodo por la API (HU-M2-14), con base de datos propia porque cambia el periodo activo.</summary>
[Trait("Module", "M2")]
[Trait("Layer", "Integration")]
public sealed class AcademicPeriodApiTests(AuthFixture fixture) : IClassFixture<AuthFixture>
{
    [Fact]
    [Trait("HU", "HU-M2-14")]
    public async Task AdminClosesThePeriodOnceEverythingIsTerminalAndTheClosedPeriodIsFrozen()
    {
        var admin = await AdminAsync();
        Guid period;
        await using (var db = fixture.Context())
        {
            period = (await db.AcademicPeriods.SingleAsync(p => p.IsActive)).Id;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-4));
        var periodPath = $"/api/v1/academic-periods/{period}";

        // Actividad creada mientras el periodo sigue abierto; pendiente, bloquea el cierre.
        var start = DateTime.UtcNow.AddHours(2);
        var activity = await Json(
            await admin.PostAsJsonAsync("/api/v1/activities", new { periodId = period, title = "Cierre", modality = "IN_PERSON", location = "Aula 1", startsAt = start, endsAt = start.AddHours(1), requiresRegistration = false }),
            HttpStatusCode.Created);

        // Con actividades pendientes no se cierra, y una fecha final pasada no es válida.
        Assert.Equal(HttpStatusCode.Conflict, (await admin.PostAsJsonAsync(periodPath + "/close", new { successorLabel = "2027-I" })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.PutAsJsonAsync(periodPath, new { label = "2026-II", endDate = today.AddDays(-1) })).StatusCode);
        var edited = await Json(await admin.PutAsJsonAsync(periodPath, new { label = "2026-II", endDate = today }), HttpStatusCode.OK);
        Assert.Equal("ACTIVE", edited.GetProperty("status").GetString());

        var activityPath = $"/api/v1/activities/{activity.GetProperty("id").GetGuid()}";
        Assert.Equal(HttpStatusCode.Conflict, (await admin.PostAsJsonAsync(periodPath + "/close", new { successorLabel = "2027-I" })).StatusCode);

        // Cancelada la actividad, todo queda en estado terminal.
        (await admin.PostAsJsonAsync(activityPath + "/cancel", new { reason = "Fin de periodo" })).EnsureSuccessStatusCode();

        // El cierre abre el siguiente periodo activo y un reintento devuelve el mismo sucesor.
        var successor = await Json(await admin.PostAsJsonAsync(periodPath + "/close", new { successorLabel = "2027-I" }), HttpStatusCode.OK);
        Assert.Equal("ACTIVE", successor.GetProperty("status").GetString());
        Assert.Equal("2027-I", successor.GetProperty("label").GetString());
        var retry = await Json(await admin.PostAsJsonAsync(periodPath + "/close", new { successorLabel = "2027-I" }), HttpStatusCode.OK);
        Assert.Equal(successor.GetProperty("id").GetGuid(), retry.GetProperty("id").GetGuid());

        // El periodo cerrado ya no se modifica, y el cierre queda auditado.
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.PutAsJsonAsync(periodPath, new { label = "Otro", endDate = (string?)null })).StatusCode);
        await using (var db = fixture.Context())
        {
            var closed = await db.AcademicPeriods.SingleAsync(p => p.Id == period);
            Assert.False(closed.IsActive);
            Assert.Equal("2026-II", closed.Label);
            Assert.Equal(successor.GetProperty("id").GetGuid(), (await db.AcademicPeriods.SingleAsync(p => p.IsActive)).Id);
            Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "PERIOD_CLOSED" && e.ResourceId == period));
        }

        // Ya no se crean actividades en el periodo cerrado.
        Assert.Equal(
            HttpStatusCode.UnprocessableEntity,
            (await admin.PostAsJsonAsync("/api/v1/activities", new { periodId = period, title = "Tarde", modality = "IN_PERSON", location = "Aula 1", startsAt = start, endsAt = start.AddHours(1), requiresRegistration = false })).StatusCode);
    }

    private static async Task<JsonElement> Json(HttpResponseMessage response, HttpStatusCode expected)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"{(int)response.StatusCode}: {body}");
        return JsonDocument.Parse(body).RootElement.Clone();
    }

    private async Task<HttpClient> AdminAsync()
    {
        var email = $"{Guid.NewGuid():N}@ucb.edu.bo";
        var password = TestCredentials.NewValid();
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            EmailConfirmed = true,
            Status = AccountStatus.ACTIVE,
            SecurityStamp = Guid.NewGuid().ToString(),
        };
        user.PasswordHash = new PasswordHasher<AppUser>().HashPassword(user, password);
        await using (var db = fixture.Context())
        {
            db.Users.Add(user);
            db.Profiles.Add(new Profile { UserId = user.Id, FirstName = "Admin", LastName = "Periodo" });
            db.RoleAssignments.Add(RoleAssignment.Assign(user.Id, AssignedRole.ADMIN, RoleScope.GLOBAL, null, user.Id));
            await db.SaveChangesAsync();
        }

        var client = fixture.Client();
        var tokens = await (await client.PostAsJsonAsync("login", new { email, password })).Content.ReadFromJsonAsync<TokenResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);
        return client;
    }
}
