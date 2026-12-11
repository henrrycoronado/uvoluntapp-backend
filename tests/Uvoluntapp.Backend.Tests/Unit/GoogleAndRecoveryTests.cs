using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System;
using Uvoluntapp.Backend.Application.DTOs.Accounts;
using Uvoluntapp.Backend.Application.Exceptions.Accounts;
using Uvoluntapp.Backend.Application.Interfaces.Accounts;
using Uvoluntapp.Backend.Application.Interfaces.Common;
using Uvoluntapp.Backend.Application.Services.Accounts;
using Uvoluntapp.Backend.Domain.Entities.Accounts;
using Uvoluntapp.Backend.Domain.Policies;
using Uvoluntapp.Backend.Domain.Utils.Enums;
using Uvoluntapp.Backend.Domain.Utils.Exceptions;
using Xunit;

namespace Uvoluntapp.Backend.Tests.Unit;

[Trait("Module", "M1")]
[Trait("Layer", "Unit")]
public sealed class GoogleAndRecoveryTests
{
    [Fact]
    [Trait("HU", "HU-M1-08")]
    public async Task RejectsAnAudienceNotInTheConfiguredList()
    {
        var validator = new FakeGoogleValidator(new("sub", "a@example.com", true, "wrong", null));

        await Assert.ThrowsAsync<AccountException>(() =>
            new GoogleAuthService(validator, new FakeGoogleAccounts())
                .AuthenticateAsync(
                    new GoogleAuthRequest("token"),
                    new[] { "expected" }));
    }

    [Fact]
    [Trait("HU", "HU-M1-08")]
    public async Task RejectsAnUnverifiedGoogleEmail()
    {
        var validator = new FakeGoogleValidator(new("sub", "a@example.com", false, "expected", null));

        await Assert.ThrowsAsync<AccountException>(() =>
            new GoogleAuthService(validator, new FakeGoogleAccounts())
                .AuthenticateAsync(
                    new GoogleAuthRequest("token"),
                    new[] { "expected" }));
    }

    [Fact]
    [Trait("HU", "HU-M1-08")]
    public void AllowsLinkingOnlyWhenBothEmailsAreVerified()
    {
        var identity = new GoogleIdentity("sub", "a@example.com", true, null);

        var decision = GoogleAccountLinkingPolicy.Decide(identity, true, true);

        Assert.True(decision.LinkExisting);
        Assert.False(decision.IsNewAccount);
        Assert.Throws<DomainRuleViolationException>(() =>
            GoogleAccountLinkingPolicy.Decide(identity, true, false));
    }

    [Fact]
    [Trait("HU", "HU-M1-08")]
    [Trait("HU", "HU-M1-12")]
    public async Task FirstExternalLoginIsPendingApproval()
    {
        var accounts = new FakeGoogleAccounts();
        var result = await AuthenticateAsync(
            accounts,
            new("sub", "a@example.com", true, "expected", null));

        Assert.Equal(AccountStatus.PENDING_APPROVAL.ToString(), result.AccountStatus);
        Assert.True(result.IsNewAccount);
    }

    [Fact]
    [Trait("HU", "HU-M1-08")]
    public async Task InstitutionalHostedDomainIsActive()
    {
        var accounts = new FakeGoogleAccounts();
        var result = await AuthenticateAsync(
            accounts,
            new("sub", "a@ucb.edu.bo", true, "expected", "ucb.edu.bo"));

        Assert.Equal(AccountStatus.ACTIVE.ToString(), result.AccountStatus);
        Assert.True(accounts.CreatedInstitutionalEmailVerified);
    }

    [Fact]
    [Trait("HU", "HU-M1-09")]
    public void RecoveryCodeExpiresAndCannotBeReused()
    {
        var issuedAt = new DateTime(2026, 11, 19, 8, 0, 0, DateTimeKind.Utc);
        var expired = PasswordRecoveryToken.Create(Guid.NewGuid(), "123456", issuedAt, "person@example.com");
        Assert.Equal(OneTimeCodeRejectionReason.EXPIRED, expired.Verify("123456", issuedAt.AddMinutes(10)).RejectionReason);

        var valid = PasswordRecoveryToken.Create(Guid.NewGuid(), "123456", issuedAt, "person@example.com");
        Assert.True(valid.Verify("123456", issuedAt.AddMinutes(1)).IsValid);
        Assert.Equal(OneTimeCodeRejectionReason.ALREADY_USED, valid.Verify("123456", issuedAt.AddMinutes(2)).RejectionReason);
    }

    [Fact]
    [Trait("HU", "HU-M1-09")]
    public void RecoveryCodeValidityIsConfigurable()
    {
        var issuedAt = new DateTime(2026, 11, 19, 8, 0, 0, DateTimeKind.Utc);
        var token = PasswordRecoveryToken.Create(Guid.NewGuid(), "123456", issuedAt, "person@example.com", validityMinutes: 3);

        Assert.Equal(issuedAt.AddMinutes(3), token.ExpiresAt);
        Assert.Throws<ArgumentException>(() => PasswordRecoveryToken.Create(Guid.NewGuid(), "12345a", issuedAt, "person@example.com"));
    }

    [Fact]
    [Trait("HU", "HU-M1-09")]
    public void WrongRecoveryCodesAddUpToLockout()
    {
        var issuedAt = new DateTime(2026, 11, 19, 8, 0, 0, DateTimeKind.Utc);
        var token = PasswordRecoveryToken.Create(Guid.NewGuid(), "123456", issuedAt, "person@example.com");

        Assert.Equal(OneTimeCodeRejectionReason.INVALID_CODE, token.Verify("000000", issuedAt, maxAttempts: 3).RejectionReason);
        Assert.Equal(OneTimeCodeRejectionReason.INVALID_CODE, token.Verify("000001", issuedAt, maxAttempts: 3).RejectionReason);
        Assert.Equal(OneTimeCodeRejectionReason.ATTEMPTS_EXHAUSTED, token.Verify("000002", issuedAt, maxAttempts: 3).RejectionReason);
        Assert.Equal(OneTimeCodeRejectionReason.ATTEMPTS_EXHAUSTED, token.Verify("123456", issuedAt, maxAttempts: 3).RejectionReason);
        Assert.Null(token.UsedAt);
    }

    [Fact]
    [Trait("HU", "HU-M1-09")]
    public async Task ResetRejectsWrongCodesSavesAttemptsAndLocksOut()
    {
        var store = new FakeRecoveryAccounts(Guid.NewGuid());
        await RequestRecoveryAsync(store);
        var service = RecoveryServiceFor(store, new FakeEmailSender(), maxAttempts: 2);

        var first = await Assert.ThrowsAsync<AccountException>(() => service.ResetAsync(new ResetPasswordRequest("person@example.com", "999999", "Nueva-Clave-1"), "127.0.0.1"));
        Assert.Equal(AccountError.InvalidCode, first.Error);
        var second = await Assert.ThrowsAsync<AccountException>(() => service.ResetAsync(new ResetPasswordRequest("person@example.com", "999998", "Nueva-Clave-1"), "127.0.0.1"));
        Assert.Equal(AccountError.TooManyAttempts, second.Error);
        Assert.Equal(2, store.SavedAttempts);
        Assert.Equal(0, store.PasswordChanges);
    }

    [Fact]
    [Trait("HU", "HU-M1-09")]
    public async Task ResetWithTheMailedCodeChangesThePasswordOnce()
    {
        var store = new FakeRecoveryAccounts(Guid.NewGuid());
        var mail = new FakeEmailSender();
        var service = RecoveryServiceFor(store, mail);
        await service.RequestAsync(new ForgotPasswordRequest("person@example.com"), "127.0.0.1");
        var code = System.Text.RegularExpressions.Regex.Match(mail.LastMessage, @"\b[0-9]{6}\b").Value;

        await service.ResetAsync(new ResetPasswordRequest("person@example.com", code, "Nueva-Clave-1"), "127.0.0.1");
        Assert.Equal(1, store.PasswordChanges);
        await Assert.ThrowsAsync<AccountException>(() => service.ResetAsync(new ResetPasswordRequest("person@example.com", code, "Nueva-Clave-1"), "127.0.0.1"));
        Assert.Equal(1, store.PasswordChanges);
    }

    [Fact]
    [Trait("HU", "HU-M1-09")]
    public async Task RecoveryResponseIsIdenticalWhetherAccountExists()
    {
        var known = new FakeRecoveryAccounts(Guid.NewGuid());
        var unknown = new FakeRecoveryAccounts(null);
        var knownResponse = await RequestRecoveryAsync(known);
        var unknownResponse = await RequestRecoveryAsync(unknown);

        Assert.Equal(knownResponse.Message, unknownResponse.Message);
        Assert.Equal(1, known.SavedTokens);
        Assert.Equal(0, unknown.SavedTokens);
    }

    [Fact]
    [Trait("HU", "HU-M1-08")]
    public async Task InstitutionalGoogleAccountOpensASession()
    {
        var issuer = new FakeSessionIssuer();
        var response = await new GoogleAuthService(
                new FakeGoogleValidator(new GoogleTokenClaims("sub-1", "ana@ucb.edu.bo", true, "expected", "ucb.edu.bo")),
                new FakeGoogleAccounts(),
                issuer)
            .AuthenticateAsync(new GoogleAuthRequest("token") { Phone = "70000000", FirstName = "Ana", LastName = "Paz" }, new[] { "expected" });

        Assert.Equal("ACTIVE", response.AccountStatus);
        Assert.NotNull(response.Tokens);
        Assert.Equal(1, issuer.Issued);
    }

    [Fact]
    [Trait("HU", "HU-M1-08")]
    public async Task InstitutionalGoogleSignupRequiresContactDataBeforeIssuingSession()
    {
        var issuer = new FakeSessionIssuer();
        var service = new GoogleAuthService(new FakeGoogleValidator(new("sub", "ana@ucb.edu.bo", true, "aud", "ucb.edu.bo")), new FakeGoogleAccounts(), issuer);
        var result = await service.AuthenticateAsync(new GoogleAuthRequest("token"), new[] { "aud" });
        Assert.True(result.RequiresProfileData);
        Assert.Null(result.Tokens);
        Assert.Equal(0, issuer.Issued);
    }

    [Fact]
    [Trait("HU", "HU-M1-08")]
    [Trait("HU", "HU-M1-12")]
    public async Task NewExternalGoogleAccountWaitsForApprovalWithoutSession()
    {
        var issuer = new FakeSessionIssuer();
        var response = await new GoogleAuthService(
                new FakeGoogleValidator(new GoogleTokenClaims("sub-2", "ana@gmail.com", true, "expected", null)),
                new FakeGoogleAccounts(),
                issuer)
            .AuthenticateAsync(new GoogleAuthRequest("token") { Phone = "70000000", FirstName = "Ana", LastName = "Paz" }, new[] { "expected" });

        Assert.Equal("PENDING_APPROVAL", response.AccountStatus);
        Assert.Null(response.Tokens);
        Assert.Equal(0, issuer.Issued);
    }

    [Fact]
    [Trait("HU", "HU-M1-08")]
    [Trait("HU", "HU-M1-12")]
    public async Task NewExternalGoogleAccountAsksForApprovalDataWithGoogleNames()
    {
        var response = await AuthenticateAsync(
            new FakeGoogleAccounts(),
            new("sub-3", "ana@gmail.com", true, "expected", null, "Ana", "Paz"));

        Assert.True(response.RequiresApprovalData);
        Assert.Equal("ana@gmail.com", response.Email);
        Assert.Equal(("Ana", "Paz"), (response.FirstName, response.LastName));
    }

    [Fact]
    [Trait("HU", "HU-M1-08")]
    public async Task InstitutionalGoogleAccountNeedsNoApprovalData()
    {
        var response = await AuthenticateAsync(
            new FakeGoogleAccounts(),
            new("sub-4", "ana@ucb.edu.bo", true, "expected", "ucb.edu.bo", "Ana", "Paz"));

        Assert.False(response.RequiresApprovalData);
        Assert.Null(response.FirstName);
    }

    private static Task<GoogleAuthResponse> AuthenticateAsync(
        FakeGoogleAccounts accounts,
        GoogleTokenClaims claims) =>
        new GoogleAuthService(new FakeGoogleValidator(claims), accounts)
            .AuthenticateAsync(new GoogleAuthRequest("token") { Phone = "70000000", FirstName = "Ana", LastName = "Paz" }, new[] { "expected" });

    private static Task<MessageResponse> RequestRecoveryAsync(FakeRecoveryAccounts accounts) =>
        RecoveryServiceFor(accounts, new FakeEmailSender())
        .RequestAsync(new ForgotPasswordRequest("person@example.com"), "127.0.0.1");

    private static RecoveryService RecoveryServiceFor(FakeRecoveryAccounts accounts, FakeEmailSender mail, int maxAttempts = 5) =>
        new(
            accounts,
            new FakeCodes(),
            new FakeRateLimiter(),
            mail,
            new FakeLinks(),
            new RecoveryCodeSettings(MaxAttempts: maxAttempts),
            TimeProvider.System);

    private sealed class FakeGoogleValidator(GoogleTokenClaims claims) : IGoogleTokenValidator
    {
        public Task<GoogleTokenClaims?> ValidateAsync(
            string idToken,
            IReadOnlyCollection<string> allowedAudiences,
            CancellationToken cancellationToken = default) => Task.FromResult<GoogleTokenClaims?>(claims);
    }

    private sealed class FakeSessionIssuer : ISessionIssuer
    {
        public int Issued { get; private set; }

        public Task<TokenPair> IssueAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            Issued++;
            return Task.FromResult(new TokenPair { AccessToken = "a", RefreshToken = "r", ExpiresAt = DateTime.UtcNow.AddHours(1) });
        }
    }

    private sealed class FakeGoogleAccounts : IGoogleAccountStore
    {
        public bool CreatedInstitutionalEmailVerified { get; private set; }

        public Task<GoogleAccountRecord?> FindByEmailAsync(string email, CancellationToken cancellationToken) =>
            Task.FromResult<GoogleAccountRecord?>(null);

        public Task<GoogleAccountRecord?> FindBySubjectAsync(string subject, CancellationToken cancellationToken) =>
            Task.FromResult<GoogleAccountRecord?>(null);

        public Task<GoogleAccountRecord> CreateAsync(
            GoogleIdentity identity,
            AccountStatus status,
            bool institutionalEmailVerified,
            string? phone,
            CancellationToken cancellationToken)
        {
            CreatedInstitutionalEmailVerified = institutionalEmailVerified;
            return Task.FromResult(new GoogleAccountRecord(Guid.NewGuid(), identity.Email, true, status));
        }

        public Task<bool> HasApprovalRequestAsync(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult(false);

        public Task LinkAsync(Guid userId, GoogleIdentity identity, CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }

    private sealed class FakeRecoveryAccounts(Guid? userId) : IRecoveryAccountStore
    {
        public int SavedTokens { get; private set; }

        public Task<Guid?> FindUserIdByEmailAsync(string normalizedEmail, CancellationToken cancellationToken) =>
            Task.FromResult(userId);

        public int SavedAttempts { get; private set; }

        public int PasswordChanges { get; private set; }

        private PasswordRecoveryToken? Latest { get; set; }

        public Task IssueAsync(PasswordRecoveryToken token, DateTime utcNow, CancellationToken cancellationToken)
        {
            SavedTokens++;
            Latest = token;
            return Task.CompletedTask;
        }

        public Task<PasswordRecoveryToken?> FindActiveAsync(string normalizedEmail, CancellationToken cancellationToken) =>
            Task.FromResult(Latest is { UsedAt: null } && Latest.NormalizedEmail == normalizedEmail ? Latest : null);

        public Task SaveAttemptAsync(PasswordRecoveryToken token, CancellationToken cancellationToken)
        {
            SavedAttempts++;
            return Task.CompletedTask;
        }

        public Task SetPasswordAsync(PasswordRecoveryToken claimed, string newPassword, DateTime utcNow, CancellationToken cancellationToken)
        {
            PasswordChanges++;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeCodes : IOneTimeCodeGenerator
    {
        public string Create() => "246810";
    }

    private sealed class FakeRateLimiter : IAccountRateLimiter
    {
        public Task CheckAsync(string operation, string accountKey, string ipAddress, CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }

    private sealed class FakeEmailSender : IEmailSender
    {
        public string LastMessage { get; private set; } = string.Empty;

        public Task SendAsync(string recipient, string subject, string message, CancellationToken cancellationToken)
        {
            LastMessage = message;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeLinks : IWebLinks
    {
        public string PasswordReset(string email) => "https://web/restablecer?correo=" + email;

        public string CreatePassword(string email) => "https://web/crear-contrasena";
    }
}
