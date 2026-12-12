using Uvoluntapp.Backend.Application.DTOs.Accounts;
using Uvoluntapp.Backend.Application.Exceptions.Accounts;
using Uvoluntapp.Backend.Application.Interfaces.Accounts;
using Uvoluntapp.Backend.Application.Interfaces.Common;
using Uvoluntapp.Backend.Domain.Entities.Accounts;
using Uvoluntapp.Backend.Domain.Utils.Enums;

namespace Uvoluntapp.Backend.Application.Services.Accounts;

public sealed class RecoveryService(
    IRecoveryAccountStore accounts,
    IOneTimeCodeGenerator codes,
    IAccountRateLimiter limits,
    IEmailSender emailSender,
    IWebLinks links,
    RecoveryCodeSettings settings,
    TimeProvider clock)
{
    private const string GenericMessage = "Si la cuenta existe, recibirás un código de recuperación en tu correo.";

    public async Task<MessageResponse> RequestAsync(
        ForgotPasswordRequest request,
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var email = request.Email.Trim().ToUpperInvariant();
        await limits.CheckAsync("password-recovery", email, ipAddress, cancellationToken);
        var userId = await accounts.FindUserIdByEmailAsync(email, cancellationToken);
        if (userId is not null)
        {
            var now = clock.GetUtcNow().UtcDateTime;
            var code = codes.Create();
            await accounts.IssueAsync(
                PasswordRecoveryToken.Create(userId.Value, code, now, email, settings.ValidityMinutes),
                now,
                cancellationToken);
            await emailSender.SendAsync(
                request.Email.Trim(),
                "Código de recuperación de contraseña",
                $"Tu código para crear una contraseña nueva es {code}. Vence en {settings.ValidityMinutes} minutos y sirve una sola vez. Ingrésalo en {links.PasswordReset(request.Email.Trim())}. Si no lo pediste, ignora este correo.",
                cancellationToken);
        }

        return new MessageResponse { Message = GenericMessage };
    }

    public async Task<MessageResponse> ResetAsync(
        ResetPasswordRequest request,
        string ipAddress,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var email = request.Email.Trim().ToUpperInvariant();
        await limits.CheckAsync("password-reset", email, ipAddress, cancellationToken);
        var token = await accounts.FindActiveAsync(email, cancellationToken)
            ?? throw new AccountException(AccountError.InvalidCode);
        var now = clock.GetUtcNow().UtcDateTime;
        var result = token.Verify(request.Code.Trim(), now, settings.MaxAttempts);
        if (!result.IsValid)
        {
            await accounts.SaveAttemptAsync(token, cancellationToken);
            throw new AccountException(result.RejectionReason == OneTimeCodeRejectionReason.ATTEMPTS_EXHAUSTED
                ? AccountError.TooManyAttempts
                : AccountError.InvalidCode);
        }

        // Valida la contraseña nueva, revoca todas las sesiones y deja el evento en la auditoría.
        await accounts.SetPasswordAsync(token, request.NewPassword, now, cancellationToken);
        return new MessageResponse { Message = "Contraseña restablecida. Inicia sesión con la nueva." };
    }
}
