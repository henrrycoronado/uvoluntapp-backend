using System.ComponentModel.DataAnnotations;
using Uvoluntapp.Backend.Domain.Utils.Constants;

namespace Uvoluntapp.Backend.Application.DTOs.Accounts;

public sealed record ResetPasswordRequest
{
    public ResetPasswordRequest()
    {
    }

    public ResetPasswordRequest(string email, string code, string newPassword)
    {
        Email = email;
        Code = code;
        NewPassword = newPassword;
    }

    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    [RegularExpression("^[0-9]{6}$", ErrorMessage = "El código debe tener seis dígitos.")]
    public string Code { get; init; } = string.Empty;

    [Required]
    [MinLength(8)]
    [MaxLength(FieldLimits.Password)]
    public string NewPassword { get; init; } = string.Empty;
}
