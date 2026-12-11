using System;
using System.Linq;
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
using Xunit;

namespace Uvoluntapp.Backend.Tests.Integration.Accounts;

/// <summary>Aprobación de cuentas externas (HU-M1-12) y promoción a ADMIN con doble aprobación (HU-M1-11) por la API.</summary>
[Trait("Module", "M1")]
[Trait("Layer", "Integration")]
public sealed class AdministrationApiTests(AuthFixture fixture) : IClassFixture<AuthFixture>
{
    private const string Approvals = "/api/v1/accounts/approval-requests";
    private const string Grants = "/api/v1/admin-grants";

    [Fact]
    [Trait("HU", "HU-M1-12")]
    [Trait("HU", "HU-M1-06")]
    public async Task AdminApprovesOrRejectsExternalAccountsOnceAndEveryDecisionIsAudited()
    {
        var admin = await ClientAsync(AccountStatus.ACTIVE, admin: true);
        var volunteer = await ClientAsync(AccountStatus.ACTIVE, admin: false);
        var (approvedUser, approvedRequest) = await PendingExternalAsync();
        var (rejectedUser, rejectedRequest) = await PendingExternalAsync();

        // Solo un ADMIN ve y resuelve solicitudes.
        Assert.Equal(HttpStatusCode.Forbidden, (await volunteer.Http.GetAsync(Approvals)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await volunteer.Http.PostAsync($"{Approvals}/{approvedRequest}/approve", null)).StatusCode);
        var pending = await Json(await admin.Http.GetAsync(Approvals + "?status=PENDING_APPROVAL&pageSize=100"), HttpStatusCode.OK);
        Assert.Contains(pending.GetProperty("items").EnumerateArray(), i => i.GetProperty("id").GetGuid() == approvedRequest);

        // Aprobar activa y verifica la cuenta; resolver dos veces es un conflicto.
        Assert.Equal(HttpStatusCode.OK, (await admin.Http.PostAsync($"{Approvals}/{approvedRequest}/approve", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await admin.Http.PostAsync($"{Approvals}/{approvedRequest}/approve", null)).StatusCode);

        // Rechazar exige motivo.
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.Http.PostAsJsonAsync($"{Approvals}/{rejectedRequest}/reject", new { reason = "" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.Http.PostAsJsonAsync($"{Approvals}/{rejectedRequest}/reject", new { reason = "Sin vínculo con la UCB" })).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await admin.Http.PostAsJsonAsync($"{Approvals}/{rejectedRequest}/reject", new { reason = "Otra vez" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.Http.PostAsync($"{Approvals}/{Guid.NewGuid()}/approve", null)).StatusCode);

        await using var db = fixture.Context();
        var active = await db.Users.SingleAsync(u => u.Id == approvedUser);
        Assert.Equal(AccountStatus.ACTIVE, active.Status);
        Assert.Equal(admin.UserId, active.VerifiedBy);
        Assert.Equal(AccountStatus.REJECTED, (await db.Users.SingleAsync(u => u.Id == rejectedUser)).Status);
        var rejected = await db.AccountApprovalRequests.SingleAsync(r => r.Id == rejectedRequest);
        Assert.Equal("Sin vínculo con la UCB", rejected.RejectionReason);
        Assert.Equal(admin.UserId, rejected.ReviewedBy);
        Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "ACCOUNT_APPROVED" && e.ActorId == admin.UserId));
        Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "ACCOUNT_REJECTED" && e.ActorId == admin.UserId));
    }

    [Fact]
    [Trait("HU", "HU-M1-11")]
    [Trait("HU", "HU-M1-06")]
    public async Task PromotionToAdminNeedsTwoDistinctActiveAdminsAndNeverTheBeneficiary()
    {
        var requester = await ClientAsync(AccountStatus.ACTIVE, admin: true);
        var second = await ClientAsync(AccountStatus.ACTIVE, admin: true);
        var beneficiary = await ClientAsync(AccountStatus.ACTIVE, admin: false);
        var suspended = await ClientAsync(AccountStatus.ACTIVE, admin: false);

        // Solo ADMIN solicita; nadie se propone a sí mismo ni propone una cuenta inactiva.
        Assert.Equal(HttpStatusCode.Forbidden, (await beneficiary.Http.PostAsJsonAsync(Grants, new { beneficiaryId = beneficiary.UserId })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await requester.Http.PostAsJsonAsync(Grants, new { beneficiaryId = requester.UserId })).StatusCode);
        await SetStatusAsync(suspended.UserId, AccountStatus.SUSPENDED);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await requester.Http.PostAsJsonAsync(Grants, new { beneficiaryId = suspended.UserId })).StatusCode);

        var created = await Json(await requester.Http.PostAsJsonAsync(Grants, new { beneficiaryId = beneficiary.UserId }), HttpStatusCode.Created);
        var grantId = created.GetProperty("id").GetGuid();
        Assert.Equal("PENDING", created.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, (await requester.Http.PostAsJsonAsync(Grants, new { beneficiaryId = beneficiary.UserId })).StatusCode);

        // Una aprobación no basta y el mismo ADMIN no aprueba dos veces.
        var first = await Json(await requester.Http.PostAsync($"{Grants}/{grantId}/approve", null), HttpStatusCode.OK);
        Assert.Equal("PENDING", first.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, (await requester.Http.PostAsync($"{Grants}/{grantId}/approve", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await beneficiary.Http.PostAsync($"{Grants}/{grantId}/approve", null)).StatusCode);

        // La segunda aprobación de otro ADMIN activo otorga el rol global.
        var approved = await Json(await second.Http.PostAsync($"{Grants}/{grantId}/approve", null), HttpStatusCode.OK);
        Assert.Equal("APPROVED", approved.GetProperty("status").GetString());
        Assert.Equal(2, approved.GetProperty("approvals").GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, (await second.Http.PostAsJsonAsync($"{Grants}/{grantId}/reject", new { reason = "Tarde" })).StatusCode);

        await using (var db = fixture.Context())
        {
            Assert.True(await db.RoleAssignments.AnyAsync(r => r.UserId == beneficiary.UserId && r.Role == AssignedRole.ADMIN && r.Scope == RoleScope.GLOBAL));
            Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "ADMIN_GRANT_REQUESTED" && e.ResourceId == grantId));
            Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "ROLE_ASSIGNED" && e.ActorId == second.UserId));
        }

        // Un rechazo exige motivo y cierra la solicitud.
        var other = await ClientAsync(AccountStatus.ACTIVE, admin: false);
        var toReject = (await Json(await requester.Http.PostAsJsonAsync(Grants, new { beneficiaryId = other.UserId }), HttpStatusCode.Created)).GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await second.Http.PostAsJsonAsync($"{Grants}/{toReject}/reject", new { reason = "" })).StatusCode);
        var rejected = await Json(await second.Http.PostAsJsonAsync($"{Grants}/{toReject}/reject", new { reason = "No corresponde" }), HttpStatusCode.OK);
        Assert.Equal("REJECTED", rejected.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, (await requester.Http.PostAsync($"{Grants}/{toReject}/approve", null)).StatusCode);
        await using (var db = fixture.Context())
        {
            Assert.Equal(2, await db.AuditEvents.CountAsync(e => e.Action == "ADMIN_GRANT_APPROVED" && e.ResourceId == grantId));
            Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "ADMIN_GRANT_REJECTED" && e.ResourceId == toReject && e.ActorId == second.UserId));
        }

        var listing = await Json(await requester.Http.GetAsync(Grants + "?status=REJECTED&pageSize=100"), HttpStatusCode.OK);
        Assert.Contains(listing.GetProperty("items").EnumerateArray(), i => i.GetProperty("id").GetGuid() == toReject);
    }

    private static async Task<JsonElement> Json(HttpResponseMessage response, HttpStatusCode expected)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"{(int)response.StatusCode}: {body}");
        return JsonDocument.Parse(body).RootElement.Clone();
    }

    private async Task SetStatusAsync(Guid userId, AccountStatus status)
    {
        await using var db = fixture.Context();
        var user = await db.Users.SingleAsync(u => u.Id == userId);
        user.Status = status;
        await db.SaveChangesAsync();
    }

    private async Task<(Guid UserId, Guid RequestId)> PendingExternalAsync()
    {
        var email = $"{Guid.NewGuid():N}@gmail.com";
        var user = NewUser(email, AccountStatus.PENDING_APPROVAL);
        var request = new AccountApprovalRequest { UserId = user.Id, FirstName = "Ana", LastName = "Externa", Relationship = "Exalumna" };
        await using var db = fixture.Context();
        db.Users.Add(user);
        db.Profiles.Add(new Profile { UserId = user.Id, FirstName = "Ana", LastName = "Externa" });
        db.AccountApprovalRequests.Add(request);
        await db.SaveChangesAsync();
        return (user.Id, request.Id);
    }

    private static AppUser NewUser(string email, AccountStatus status) => new()
    {
        Id = Guid.NewGuid(),
        UserName = email,
        NormalizedUserName = email.ToUpperInvariant(),
        Email = email,
        NormalizedEmail = email.ToUpperInvariant(),
        EmailConfirmed = true,
        Status = status,
        SecurityStamp = Guid.NewGuid().ToString(),
    };

    private async Task<Actor> ClientAsync(AccountStatus status, bool admin)
    {
        var email = $"{Guid.NewGuid():N}@ucb.edu.bo";
        var password = TestCredentials.NewValid();
        var user = NewUser(email, status);
        user.PasswordHash = new PasswordHasher<AppUser>().HashPassword(user, password);
        await using (var db = fixture.Context())
        {
            db.Users.Add(user);
            db.Profiles.Add(new Profile { UserId = user.Id, FirstName = "Persona", LastName = admin ? "Admin" : "Voluntaria" });
            if (admin)
            {
                db.RoleAssignments.Add(RoleAssignment.Assign(user.Id, AssignedRole.ADMIN, RoleScope.GLOBAL, null, user.Id));
            }

            await db.SaveChangesAsync();
        }

        var client = fixture.Client();
        var tokens = await (await client.PostAsJsonAsync("login", new { email, password })).Content.ReadFromJsonAsync<TokenResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);
        return new Actor(user.Id, client);
    }

    private sealed record Actor(Guid UserId, HttpClient Http);
}
