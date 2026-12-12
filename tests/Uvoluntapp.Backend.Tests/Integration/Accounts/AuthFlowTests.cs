using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Http;
using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Uvoluntapp.Backend.Application.DTOs.Accounts;
using Uvoluntapp.Backend.Application.Exceptions.Accounts;
using Uvoluntapp.Backend.Domain.Utils.Enums;
using Uvoluntapp.Backend.Infrastructure.Auth;
using Uvoluntapp.Backend.Tests;
using Xunit;

namespace Uvoluntapp.Backend.Tests.Integration.Accounts;

[Trait("Module", "M1")]
[Trait("Layer", "Integration")]
public sealed class AuthFlowTests(AuthFixture fixture) : IClassFixture<AuthFixture>
{
    [Fact]
    [Trait("HU", "HU-M1-01")]
    public async Task InstitutionalRegistrationCreatesOneSessionAndAUsedCodeCannotBeReplayed()
    {
        using var client = fixture.Client();
        var request = NewRegistration("UCB.EDU.BO");
        var registered = await RegisterAsync(client, request);
        await using var db = fixture.Context();
        var user = await db.Users.SingleAsync(u => u.Email == request.Email);
        Assert.Equal(AccountStatus.PENDING_VERIFICATION, user.Status);
        var results = await Task.WhenAll(VerifyAsync(client, request.Email), VerifyAsync(client, request.Email));
        Assert.Single(results, r => r.StatusCode == HttpStatusCode.UnprocessableEntity);
        var success = Assert.Single(results, r => r.IsSuccessStatusCode);
        var verified = await success.Content.ReadFromJsonAsync<VerifyOtpResponse>();
        Assert.Equal("ACTIVE", verified!.AccountStatus);
        Assert.False(verified.RequiresApprovalData);
        Assert.NotNull(verified.Tokens);
        await db.Entry(user).ReloadAsync();
        Assert.True(user.EmailConfirmed);
        Assert.Equal(AccountStatus.ACTIVE, user.Status);
        Assert.Equal(request.Email, user.InstitutionalEmail);
        Assert.NotNull(user.InstitutionalEmailVerifiedAt);
        var session = await db.AuthSessions.SingleAsync(s => s.UserId == user.Id);
        Assert.Equal(SessionTokens.Hash(verified.Tokens.RefreshToken), session.RefreshTokenHash);
        Assert.Equal(registered, await RegisterAsync(client, request with { Password = Guid.NewGuid().ToString() }));
        Assert.True((await client.PostAsJsonAsync("login", new { request.Email, request.Password })).IsSuccessStatusCode);
    }

    [Fact]
    [Trait("HU", "HU-M1-01")]
    [Trait("HU", "HU-M1-12")]
    public async Task ExternalRegistrationRequiresMailboxProofAndCreatesOneApprovalWithAllFields()
    {
        using var client = fixture.Client();
        var request = NewRegistration("example.org");
        await RegisterAsync(client, request);
        var verified = await VerifyAsync(client, request.Email);
        verified.EnsureSuccessStatusCode();
        var json = await verified.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("PENDING_APPROVAL", json.GetProperty("accountStatus").GetString());
        Assert.True(json.GetProperty("requiresApprovalData").GetBoolean());
        Assert.False(json.TryGetProperty("tokens", out _));
        var profile = new { request.Email, firstName = "Elena", lastName = "Pérez", phone = "79000000", relationWithPastoral = "Voluntaria externa" };
        await AssertProblemAsync(await client.PostAsJsonAsync("complete-registration", profile), HttpStatusCode.Conflict);
        var cookie = Assert.Single(verified.Headers.GetValues("Set-Cookie"));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        client.DefaultRequestHeaders.Add("Cookie", cookie.Split(';')[0]);
        var completions = await Task.WhenAll(client.PostAsJsonAsync("complete-registration", profile), client.PostAsJsonAsync("complete-registration", profile));
        Assert.Single(completions, r => r.IsSuccessStatusCode);
        Assert.Single(completions, r => r.StatusCode == HttpStatusCode.Conflict);
        await AssertProblemAsync(await client.PostAsJsonAsync("login", new { request.Email, request.Password }), HttpStatusCode.UnprocessableEntity);
        await using var db = fixture.Context();
        var user = await db.Users.SingleAsync(u => u.Email == request.Email);
        var approval = await db.AccountApprovalRequests.SingleAsync(r => r.UserId == user.Id);
        Assert.Equal(AccountStatus.PENDING_APPROVAL, user.Status);
        Assert.Equal((profile.firstName, profile.lastName, profile.phone, profile.relationWithPastoral),
            (approval.FirstName, approval.LastName, approval.Phone, approval.Relationship));
        Assert.Empty(await db.AuthSessions.Where(s => s.UserId == user.Id).ToListAsync());
    }

    [Fact]
    [Trait("HU", "HU-M1-02")]
    public async Task ConcurrentRefreshHasOneWinnerAndLogoutRevokesOnlyItsSession()
    {
        using var client = fixture.Client();
        var request = NewRegistration("ucb.edu.bo");
        await RegisterAsync(client, request);
        var signup = (await (await VerifyAsync(client, request.Email)).Content.ReadFromJsonAsync<VerifyOtpResponse>())!.Tokens!;
        var login = await client.PostAsJsonAsync("login", new { request.Email, request.Password });
        var original = (await login.Content.ReadFromJsonAsync<TokenResponse>())!;
        var responses = await Task.WhenAll(
            client.PostAsJsonAsync("refresh", new { original.RefreshToken }),
            client.PostAsJsonAsync("refresh", new { original.RefreshToken }));
        var winner = Assert.Single(responses, r => r.IsSuccessStatusCode);
        await AssertProblemAsync(Assert.Single(responses, r => !r.IsSuccessStatusCode), HttpStatusCode.Unauthorized);
        var updated = (await winner.Content.ReadFromJsonAsync<TokenResponse>())!;
        Assert.NotEqual(original.AccessToken, updated.AccessToken);
        Assert.NotEqual(original.RefreshToken, updated.RefreshToken);
        await AssertProblemAsync(await client.PostAsJsonAsync("refresh", new { original.RefreshToken }), HttpStatusCode.Unauthorized);
        await AssertProblemAsync(await client.PostAsJsonAsync("logout", new { updated.RefreshToken }), HttpStatusCode.Unauthorized);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", signup.AccessToken);
        await AssertProblemAsync(await client.PostAsJsonAsync("logout", new { updated.RefreshToken }), HttpStatusCode.Unauthorized);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", updated.AccessToken);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsJsonAsync("logout", new { updated.RefreshToken })).StatusCode);
        await AssertProblemAsync(await client.PostAsJsonAsync("refresh", new { updated.RefreshToken }), HttpStatusCode.Unauthorized);
        await AssertProblemAsync(await client.PostAsJsonAsync("logout", new { updated.RefreshToken }), HttpStatusCode.Unauthorized);
        Assert.True((await client.PostAsJsonAsync("refresh", new { signup.RefreshToken })).IsSuccessStatusCode);
        await using var db = fixture.Context();
        var stored = await db.AuthSessions.SingleAsync(s => s.RefreshTokenHash == SessionTokens.Hash(updated.RefreshToken));
        Assert.NotNull(stored.RevokedAt);
    }

    [Fact]
    [Trait("HU", "HU-M1-01")]
    public async Task FiveWrongOtpsExhaustTheCodeAndResendStartsANewChallenge()
    {
        using var client = fixture.Client();
        var request = NewRegistration("example.org");
        await RegisterAsync(client, request);
        var old = fixture.Mail.Code(request.Email);
        var wrong = old == "000000" ? "000001" : "000000";
        var failures = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => client.PostAsJsonAsync("verify-otp", new { request.Email, code = wrong })));
        Assert.All(failures, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        await AssertProblemAsync(await VerifyAsync(client, request.Email), HttpStatusCode.TooManyRequests);
        var resend = await client.PostAsJsonAsync("resend-otp", new { request.Email });
        var unknown = await client.PostAsJsonAsync("resend-otp", new { email = NewRegistration("example.org").Email });
        Assert.Equal(await resend.Content.ReadAsStringAsync(), await unknown.Content.ReadAsStringAsync());
        Assert.True((await VerifyAsync(client, request.Email)).IsSuccessStatusCode);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [Trait("HU", "HU-M1-02")]
    public async Task SixthLoginIsLimitedIndependentlyByEmailAndIp(bool commonEmail)
    {
        using var shared = fixture.Client();
        var email = NewRegistration("example.net").Email;
        for (var attempt = 0; attempt < 6; attempt++)
        {
            using var unique = fixture.Client();
            var client = commonEmail ? unique : shared;
            var address = commonEmail ? (attempt % 2 == 0 ? email : email.ToUpperInvariant()) : NewRegistration("example.net").Email;
            var result = await client.PostAsJsonAsync("login", new { email = address, password = "invalid" });
            await AssertProblemAsync(result, attempt == 5 ? HttpStatusCode.TooManyRequests : HttpStatusCode.Unauthorized);
        }
    }

    [Fact]
    [Trait("HU", "HU-M1-02")]
    public async Task FailedLoginsAccumulateInIdentityAndLockOutTheAccount()
    {
        using var client = fixture.Client();
        var request = NewRegistration("ucb.edu.bo");
        await RegisterAsync(client, request);
        (await VerifyAsync(client, request.Email)).EnsureSuccessStatusCode();
        var bad = new { request.Email, password = "incorrect" };
        await AssertProblemAsync(await client.PostAsJsonAsync("login", bad), HttpStatusCode.Unauthorized);
        await using var db = fixture.Context();
        var user = await db.Users.SingleAsync(u => u.Email == request.Email);
        Assert.Equal(1, user.AccessFailedCount);
        for (var i = 1; i < 5; i++)
        {
            await AssertProblemAsync(await client.PostAsJsonAsync("login", bad), HttpStatusCode.Unauthorized);
        }

        await db.Entry(user).ReloadAsync();
        Assert.True(user.LockoutEnd > DateTimeOffset.UtcNow);
    }

    [Fact]
    [Trait("HU", "HU-M1-02")]
    [Trait("HU", "HU-M1-07")]
    public async Task ExpiredOrSuspendedSessionsCannotBeRenewed()
    {
        using var client = fixture.Client();
        var request = NewRegistration("ucb.edu.bo");
        await RegisterAsync(client, request);
        var signup = (await (await VerifyAsync(client, request.Email)).Content.ReadFromJsonAsync<VerifyOtpResponse>())!.Tokens!;
        await using var db = fixture.Context();
        var hash = SessionTokens.Hash(signup.RefreshToken);
        var session = await db.AuthSessions.SingleAsync(s => s.RefreshTokenHash == hash);
        session.ExpiresAt = DateTime.UtcNow.AddMinutes(-1);
        await db.SaveChangesAsync();
        await AssertProblemAsync(await client.PostAsJsonAsync("refresh", new { signup.RefreshToken }), HttpStatusCode.Unauthorized);

        var login = await client.PostAsJsonAsync("login", new { request.Email, request.Password });
        var second = (await login.Content.ReadFromJsonAsync<TokenResponse>())!;
        var user = await db.Users.SingleAsync(u => u.Email == request.Email);
        user.Status = AccountStatus.SUSPENDED;
        await db.SaveChangesAsync();
        await AssertProblemAsync(await client.PostAsJsonAsync("refresh", new { second.RefreshToken }), HttpStatusCode.Unauthorized);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", second.AccessToken);
        await AssertProblemAsync(await client.PostAsJsonAsync("logout", new { second.RefreshToken }), HttpStatusCode.Unauthorized);
    }

    [Fact]
    [Trait("HU", "HU-M1-01")]
    [Trait("HU", "HU-M1-09")]
    public async Task OtpExpiresInTenMinutesAndUnknownAddressesHaveTheSameFailureBudget()
    {
        using var client = fixture.Client();
        var request = NewRegistration("example.org");
        await RegisterAsync(client, request);
        var key = "uvoluntapp:auth:otp:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.Email.ToUpperInvariant())));
        var redis = fixture.Redis.GetDatabase();
        var ttl = await redis.KeyTimeToLiveAsync(key);
        Assert.InRange(ttl!.Value, TimeSpan.FromMinutes(9), TimeSpan.FromMinutes(10));
        await redis.HashSetAsync(key, "issued", DateTimeOffset.UtcNow.AddMinutes(-10).ToUnixTimeMilliseconds());
        await AssertProblemAsync(await VerifyAsync(client, request.Email), HttpStatusCode.UnprocessableEntity);

        var unknown = NewRegistration("example.org").Email;
        for (var attempt = 1; attempt <= 6; attempt++)
        {
            var response = await client.PostAsJsonAsync("verify-otp", new { email = unknown, code = "123456" });
            await AssertProblemAsync(response, attempt == 6 ? HttpStatusCode.TooManyRequests : HttpStatusCode.UnprocessableEntity);
        }
    }

    [Fact]
    [Trait("HU", "HU-M1-02")]
    public async Task RateWindowAdmitsAttemptsAgainAfterExpiry()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["AUTH_RATE_WINDOW_SECONDS"] = "1"
        }).Build();
        var limiter = new AccountRateLimiter(fixture.Redis, configuration);
        var email = NewRegistration("example.net").Email;
        var ip = new IPAddress(Guid.NewGuid().ToByteArray()).ToString();
        var attempts = Enumerable.Range(0, 8).Select(async _ =>
        {
            try
            {
                await limiter.CheckAsync("login", email, ip);
                return true;
            }
            catch (AccountException ex) when (ex.Error == AccountError.TooManyAttempts)
            {
                return false;
            }
        });
        Assert.Equal(5, (await Task.WhenAll(attempts)).Count(allowed => allowed));
        await Task.Delay(TimeSpan.FromMilliseconds(1050));
        await limiter.CheckAsync("login", email, ip);
    }

    [Fact]
    [Trait("HU", "HU-M1-01")]
    public async Task InvalidBodyReturnsValidationProblemDetails()
    {
        using var client = fixture.Client();
        await AssertProblemAsync(await client.PostAsJsonAsync("register", new { email = "invalid" }), HttpStatusCode.BadRequest);
        await AssertProblemAsync(await client.PostAsJsonAsync("verify-otp", new { email = "test@example.org", code = "00000" }), HttpStatusCode.BadRequest);
        await AssertProblemAsync(await client.PostAsJsonAsync("verify-otp", new { email = "test@example.org", code = "１２３４５６" }), HttpStatusCode.BadRequest);
    }

    [Fact]
    [Trait("HU", "HU-M1-08")]
    public async Task GoogleAccountWithoutPasswordProvesItsMailboxOnceToCreateOne()
    {
        using var client = fixture.Client();
        var email = await GoogleOnlyUserAsync(AccountStatus.ACTIVE);
        var password = Guid.NewGuid().ToString("N");

        await AssertProblemAsync(await client.PostAsJsonAsync("login", new { email, password }), HttpStatusCode.Unauthorized);
        var code = fixture.Mail.Code(email);

        var wrong = code == "000000" ? "111111" : "000000";
        await AssertProblemAsync(await client.PostAsJsonAsync("set-password", new { email, code = wrong, password }), HttpStatusCode.UnprocessableEntity);
        var set = await client.PostAsJsonAsync("set-password", new { email, code, password });
        set.EnsureSuccessStatusCode();
        var result = await set.Content.ReadFromJsonAsync<SetPasswordResponse>();
        Assert.Equal("ACTIVE", result!.AccountStatus);
        Assert.NotNull(result.Tokens);

        await AssertProblemAsync(await client.PostAsJsonAsync("set-password", new { email, code, password = "otra-clave-123" }), HttpStatusCode.UnprocessableEntity);
        Assert.True((await client.PostAsJsonAsync("login", new { email, password })).IsSuccessStatusCode);
    }

    [Fact]
    [Trait("HU", "HU-M1-08")]
    [Trait("HU", "HU-M1-12")]
    public async Task PendingGoogleAccountCreatesItsPasswordWithoutASession()
    {
        using var client = fixture.Client();
        var email = await GoogleOnlyUserAsync(AccountStatus.PENDING_APPROVAL);
        var password = Guid.NewGuid().ToString("N");
        await AssertProblemAsync(await client.PostAsJsonAsync("login", new { email, password }), HttpStatusCode.Unauthorized);

        var set = await client.PostAsJsonAsync("set-password", new { email, code = fixture.Mail.Code(email), password });
        set.EnsureSuccessStatusCode();
        var result = await set.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("PENDING_APPROVAL", result.GetProperty("accountStatus").GetString());
        Assert.False(result.TryGetProperty("tokens", out _));
        await AssertProblemAsync(await client.PostAsJsonAsync("login", new { email, password }), HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    [Trait("HU", "HU-M1-09")]
    public async Task PasswordResetCodeWorksOnceRevokesEverySessionAndIsAudited()
    {
        using var client = fixture.Client();
        var request = NewRegistration("ucb.edu.bo");
        await RegisterAsync(client, request);
        var verified = await (await VerifyAsync(client, request.Email)).Content.ReadFromJsonAsync<VerifyOtpResponse>();

        (await client.PostAsJsonAsync("forgot-password", new { email = request.Email })).EnsureSuccessStatusCode();
        Assert.DoesNotContain("token=", fixture.Mail.Message(request.Email));
        var code = fixture.Mail.Code(request.Email);
        Assert.Matches("^[0-9]{6}$", code);
        var wrong = code == "000000" ? "111111" : "000000";

        await AssertProblemAsync(await client.PostAsJsonAsync("reset-password", new { email = request.Email, code, newPassword = TestCredentials.TooShort() }), HttpStatusCode.BadRequest);
        await AssertProblemAsync(await client.PostAsJsonAsync("reset-password", new { email = request.Email, code = wrong, newPassword = Guid.NewGuid().ToString("N") }), HttpStatusCode.UnprocessableEntity);
        var password = Guid.NewGuid().ToString("N");
        (await client.PostAsJsonAsync("reset-password", new { email = request.Email, code, newPassword = password })).EnsureSuccessStatusCode();
        await AssertProblemAsync(await client.PostAsJsonAsync("reset-password", new { email = request.Email, code, newPassword = password }), HttpStatusCode.UnprocessableEntity);

        Assert.False((await client.PostAsJsonAsync("refresh", new { refreshToken = verified!.Tokens!.RefreshToken })).IsSuccessStatusCode);
        Assert.False((await client.PostAsJsonAsync("login", new { request.Email, request.Password })).IsSuccessStatusCode);
        Assert.True((await client.PostAsJsonAsync("login", new { request.Email, password })).IsSuccessStatusCode);
        await using var db = fixture.Context();
        var user = await db.Users.SingleAsync(u => u.Email == request.Email);
        Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "PASSWORD_RESET" && e.ResourceId == user.Id));
    }

    [Fact]
    [Trait("HU", "HU-M1-01")]
    public async Task RegistrationStoresThePhoneInTheProfile()
    {
        using var client = fixture.Client();
        var request = NewRegistration("ucb.edu.bo") with { Phone = "+591 70000000" };
        await RegisterAsync(client, request);

        await using var db = fixture.Context();
        var user = await db.Users.SingleAsync(u => u.Email == request.Email);
        Assert.Equal("+591 70000000", (await db.Profiles.SingleAsync(p => p.UserId == user.Id)).Phone);
    }

    [Fact]
    [Trait("HU", "HU-M1-01")]
    public async Task PreRegisteredInstitutionalAccountIsClaimedKeepingItsProfile()
    {
        using var client = fixture.Client();
        var email = $"{Guid.NewGuid():N}@ucb.edu.bo";
        var id = Guid.NewGuid();
        await using (var db = fixture.Context())
        {
            db.Users.Add(new Uvoluntapp.Backend.Infrastructure.Identity.AppUser
            {
                Id = id,
                UserName = email,
                NormalizedUserName = email.ToUpperInvariant(),
                Email = email,
                NormalizedEmail = email.ToUpperInvariant(),
                Status = AccountStatus.PRE_REGISTERED,
                SecurityStamp = Guid.NewGuid().ToString(),
            });
            db.Profiles.Add(new Uvoluntapp.Backend.Domain.Entities.Accounts.Profile { UserId = id, FirstName = "Histórico", LastName = "Importado" });
            await db.SaveChangesAsync();
        }

        var request = NewRegistration("ucb.edu.bo") with { Email = email };
        await RegisterAsync(client, request);
        var verified = await (await VerifyAsync(client, email)).Content.ReadFromJsonAsync<VerifyOtpResponse>();

        Assert.Equal("ACTIVE", verified!.AccountStatus);
        await using var check = fixture.Context();
        var user = await check.Users.SingleAsync(u => u.NormalizedEmail == email.ToUpperInvariant());
        Assert.Equal(id, user.Id);
        Assert.Equal("Histórico", (await check.Profiles.SingleAsync(p => p.UserId == id)).FirstName);
        Assert.True((await client.PostAsJsonAsync("login", new { email, request.Password })).IsSuccessStatusCode);
    }

    [Fact]
    [Trait("HU", "HU-M1-01")]
    [Trait("HU", "HU-M1-08")]
    public async Task RegisteringTheEmailOfAGoogleAccountSendsTheCodeToCreateItsPassword()
    {
        using var client = fixture.Client();
        var email = await GoogleOnlyUserAsync(AccountStatus.ACTIVE);
        var unknown = await RegisterAsync(client, NewRegistration("example.org"));
        var request = NewRegistration("example.org") with { Email = email };

        Assert.Equal(unknown, await RegisterAsync(client, request));
        Assert.Contains("/crear-contrasena", fixture.Mail.Message(email));
        var set = await client.PostAsJsonAsync("set-password", new { email, code = fixture.Mail.Code(email), password = request.Password });
        set.EnsureSuccessStatusCode();
        await using var db = fixture.Context();
        var user = await db.Users.SingleAsync(u => u.Email == email);
        Assert.True(await db.AuditEvents.AnyAsync(e => e.Action == "PASSWORD_CREATED" && e.ResourceId == user.Id));
    }

    [Fact]
    [Trait("HU", "HU-M1-05")]
    public async Task ProfileUpdateRejectsFieldsOverTheLimitWithProblemDetails()
    {
        using var client = fixture.Client();
        var request = NewRegistration("ucb.edu.bo");
        await RegisterAsync(client, request);
        var verified = await (await VerifyAsync(client, request.Email)).Content.ReadFromJsonAsync<VerifyOtpResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", verified!.Tokens!.AccessToken);

        await AssertProblemAsync(await client.PatchAsJsonAsync("/api/v1/profile", new { firstName = new string('a', 101) }), HttpStatusCode.BadRequest);
        await AssertProblemAsync(await client.PatchAsJsonAsync("/api/v1/profile", new { phone = new string('7', 31) }), HttpStatusCode.BadRequest);
        (await client.PatchAsJsonAsync("/api/v1/profile", new { firstName = new string('a', 100) })).EnsureSuccessStatusCode();
    }

    [Fact]
    [Trait("HU", "HU-M1-05")]
    [Trait("HU", "HU-M1-13")]
    public async Task ProfileAndAccessEmailChangesAreAuditedAndTheEmailChangeRevokesSessions()
    {
        using var client = fixture.Client();
        var request = NewRegistration("ucb.edu.bo");
        await RegisterAsync(client, request);
        var verified = await (await VerifyAsync(client, request.Email)).Content.ReadFromJsonAsync<VerifyOtpResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", verified!.Tokens!.AccessToken);

        (await client.PatchAsJsonAsync("/api/v1/profile", new { phone = "77777777" })).EnsureSuccessStatusCode();
        var newEmail = $"{Guid.NewGuid():N}@example.org";
        (await client.PostAsJsonAsync("/api/v1/profile/change-email", new { newEmail, password = request.Password })).EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync("/api/v1/profile/verify-email-change", new { code = fixture.Mail.Code(newEmail) })).EnsureSuccessStatusCode();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/profile")).StatusCode);
        await using var db = fixture.Context();
        var user = await db.Users.SingleAsync(u => u.Email == newEmail);
        var actions = await db.AuditEvents.Where(e => e.ResourceId == user.Id).Select(e => e.Action).ToListAsync();
        Assert.Contains("PROFILE_UPDATED", actions);
        Assert.Contains("ACCESS_EMAIL_CHANGED", actions);
    }

    [Fact]
    [Trait("HU", "HU-M1-12")]
    public async Task RejectedAccountSeesWhenItCanReapplyAndReappliesKeepingTheHistory()
    {
        using var client = fixture.Client();
        var password = Guid.NewGuid().ToString("N");
        var recent = await RejectedUserAsync(password, DateTime.UtcNow.AddHours(-2));
        var login = await client.PostAsJsonAsync("login", new { email = recent, password });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, login.StatusCode);
        var problem = await login.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("urn:uvoluntapp:inactive-account", problem.GetProperty("type").GetString());
        Assert.Equal("REJECTED", problem.GetProperty("accountStatus").GetString());
        Assert.Equal("Sin vínculo", problem.GetProperty("rejectionReason").GetString());
        Assert.True(problem.TryGetProperty("reapplyAvailableAt", out _));
        var tooEarly = await client.PostAsJsonAsync("reapply", Reapplication(recent, password));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooEarly.StatusCode);
        Assert.Equal("urn:uvoluntapp:reapply-too-early", (await tooEarly.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("type").GetString());

        var old = await RejectedUserAsync(password, DateTime.UtcNow.AddDays(-2));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("reapply", Reapplication(old, "otra-clave-999"))).StatusCode);
        (await client.PostAsJsonAsync("reapply", Reapplication(old, password))).EnsureSuccessStatusCode();

        await using var db = fixture.Context();
        var user = await db.Users.SingleAsync(u => u.Email == old);
        Assert.Equal(AccountStatus.PENDING_APPROVAL, user.Status);
        var requests = await db.AccountApprovalRequests.Where(r => r.UserId == user.Id).OrderBy(r => r.CreatedAt).ToListAsync();
        Assert.Equal(2, requests.Count);
        Assert.Equal(AccountApprovalStatus.REJECTED, requests[0].Status);
        Assert.Equal("Catequista", requests[1].Relationship);
    }

    private static object Reapplication(string email, string password) =>
        new { email, password, firstName = "Ana", lastName = "Paz", phone = "70000000", relationWithPastoral = "Catequista" };

    private async Task<string> RejectedUserAsync(string password, DateTime reviewedAt)
    {
        var email = $"{Guid.NewGuid():N}@example.org";
        var user = new Uvoluntapp.Backend.Infrastructure.Identity.AppUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            EmailConfirmed = true,
            Status = AccountStatus.REJECTED,
            SecurityStamp = Guid.NewGuid().ToString(),
        };
        user.PasswordHash = new Microsoft.AspNetCore.Identity.PasswordHasher<Uvoluntapp.Backend.Infrastructure.Identity.AppUser>().HashPassword(user, password);
        await using var db = fixture.Context();
        db.Users.Add(user);
        var request = new Uvoluntapp.Backend.Domain.Entities.Accounts.AccountApprovalRequest
        {
            UserId = user.Id,
            FirstName = "Ana",
            LastName = "Paz",
            Relationship = "Voluntaria",
        };
        request.Reject(user.Id, "Sin vínculo", reviewedAt);
        db.AccountApprovalRequests.Add(request);
        await db.SaveChangesAsync();
        return email;
    }

    private async Task<string> GoogleOnlyUserAsync(AccountStatus status)
    {
        var email = $"{Guid.NewGuid():N}@example.org";
        await using var db = fixture.Context();
        db.Users.Add(new Uvoluntapp.Backend.Infrastructure.Identity.AppUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            EmailConfirmed = true,
            Status = status,
            SecurityStamp = Guid.NewGuid().ToString(),
        });
        await db.SaveChangesAsync();
        return email;
    }

    private static RegisterRequest NewRegistration(string domain) => new()
    {
        Email = $"{Guid.NewGuid():N}@{domain}",
        Password = Guid.NewGuid().ToString("N"),
        FirstName = "Ana",
        LastName = "Paz",
        Phone = "70000000"
    };

    private static async Task<RegisterResponse> RegisterAsync(HttpClient client, RegisterRequest request)
    {
        using var response = await client.PostAsJsonAsync("register", request);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<RegisterResponse>())!;
    }

    private Task<HttpResponseMessage> VerifyAsync(HttpClient client, string email) =>
        client.PostAsJsonAsync("verify-otp", new { email, code = fixture.Mail.Code(email) });

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((int)expected, body.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("title").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("type").GetString()));
    }
}
