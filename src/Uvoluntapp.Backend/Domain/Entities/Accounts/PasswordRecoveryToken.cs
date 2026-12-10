using System.Security.Cryptography;
using System.Text;
using Uvoluntapp.Backend.Domain.Utils.Enums;

namespace Uvoluntapp.Backend.Domain.Entities.Accounts;

// Código OTP de seis dígitos para restablecer la contraseña. Solo se guarda su huella.
public sealed class PasswordRecoveryToken
{
    public const int CodeLength = 6;
    public const int DefaultValidityMinutes = 10;
    public const int DefaultMaxAttempts = 5;

    private PasswordRecoveryToken()
    {
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public string? NormalizedEmail { get; private set; }

    public DateTime ExpiresAt { get; private set; }

    public DateTime? UsedAt { get; private set; }

    public int Attempts { get; private set; }

    public static PasswordRecoveryToken Create(
        Guid userId,
        string code,
        DateTime issuedAt,
        string email,
        int validityMinutes = DefaultValidityMinutes)
    {
        ValidateCode(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentOutOfRangeException.ThrowIfLessThan(validityMinutes, 1);
        return new PasswordRecoveryToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = Hash(code),
            NormalizedEmail = email.Trim().ToUpperInvariant(),
            ExpiresAt = issuedAt.AddMinutes(validityMinutes),
        };
    }

    // Un código usado, caducado o sin intentos se rechaza; cada fallo suma al bloqueo.
    public OneTimeCodeVerificationResult Verify(string code, DateTime now, int maxAttempts = DefaultMaxAttempts)
    {
        if (UsedAt is not null)
        {
            return OneTimeCodeVerificationResult.Rejected(OneTimeCodeRejectionReason.ALREADY_USED);
        }

        if (now >= ExpiresAt)
        {
            return OneTimeCodeVerificationResult.Rejected(OneTimeCodeRejectionReason.EXPIRED);
        }

        if (Attempts >= maxAttempts)
        {
            return OneTimeCodeVerificationResult.Rejected(OneTimeCodeRejectionReason.ATTEMPTS_EXHAUSTED);
        }

        var matches = code is not null && CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(TokenHash),
            Encoding.ASCII.GetBytes(Hash(code)));
        if (!matches)
        {
            Attempts++;
            return OneTimeCodeVerificationResult.Rejected(
                Attempts >= maxAttempts ? OneTimeCodeRejectionReason.ATTEMPTS_EXHAUSTED : OneTimeCodeRejectionReason.INVALID_CODE);
        }

        UsedAt = now;
        return OneTimeCodeVerificationResult.Accepted;
    }

    // Invalida el código sin usarlo, por ejemplo al emitir uno nuevo o al cambiar el correo.
    public bool TryConsume(DateTime now)
    {
        if (UsedAt is not null)
        {
            return false;
        }

        UsedAt = now;
        return true;
    }

    private static string Hash(string code) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));

    private static void ValidateCode(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        if (code.Length != CodeLength || code.Any(c => c is < '0' or > '9'))
        {
            throw new ArgumentException("El código debe tener exactamente seis dígitos.", nameof(code));
        }
    }
}
