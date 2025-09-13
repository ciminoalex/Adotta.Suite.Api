using System.ComponentModel.DataAnnotations;

namespace ADOTTA.Backend.Shared.DTOs.Auth;

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
