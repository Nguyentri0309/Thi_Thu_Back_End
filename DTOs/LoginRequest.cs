using System.ComponentModel.DataAnnotations;

namespace GAM106.DTOs;

public class LoginRequest
{
    [Required]
    public string AccountType { get; set; } = string.Empty;

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
