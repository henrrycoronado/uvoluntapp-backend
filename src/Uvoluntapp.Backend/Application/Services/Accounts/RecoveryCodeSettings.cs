using Uvoluntapp.Backend.Domain.Entities.Accounts;

namespace Uvoluntapp.Backend.Application.Services.Accounts;

/// <summary>Vigencia e intentos del código de recuperación (PASSWORD_RESET_CODE_MINUTES y PASSWORD_RESET_CODE_MAX_ATTEMPTS).</summary>
public sealed record RecoveryCodeSettings(
    int ValidityMinutes = PasswordRecoveryToken.DefaultValidityMinutes,
    int MaxAttempts = PasswordRecoveryToken.DefaultMaxAttempts);
