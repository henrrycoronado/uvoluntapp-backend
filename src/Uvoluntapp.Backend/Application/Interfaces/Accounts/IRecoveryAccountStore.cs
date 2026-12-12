using Uvoluntapp.Backend.Domain.Entities.Accounts;

namespace Uvoluntapp.Backend.Application.Interfaces.Accounts;

public interface IRecoveryAccountStore
{
    Task<Guid?> FindUserIdByEmailAsync(string normalizedEmail, CancellationToken cancellationToken);

    // Guarda el código nuevo e invalida los anteriores sin usar de la misma cuenta.
    Task IssueAsync(PasswordRecoveryToken token, DateTime utcNow, CancellationToken cancellationToken);

    // Último código vigente emitido para el correo de acceso actual de la cuenta.
    Task<PasswordRecoveryToken?> FindActiveAsync(string normalizedEmail, CancellationToken cancellationToken);

    // Persiste los intentos fallidos de un código.
    Task SaveAttemptAsync(PasswordRecoveryToken token, CancellationToken cancellationToken);

    // Reemplaza la contraseña, revoca todas las sesiones activas y audita el cambio.
    Task SetPasswordAsync(PasswordRecoveryToken claimed, string newPassword, DateTime utcNow, CancellationToken cancellationToken);
}
