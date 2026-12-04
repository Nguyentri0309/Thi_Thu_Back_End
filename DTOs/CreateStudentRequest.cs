using System.ComponentModel.DataAnnotations;

namespace GAM106.DTOs;

public class CreateStudentRequest
{
    [Required]
    public string MSSV { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public DateOnly DateOfBirth { get; set; }

    [Required]
    public string Email { get; set; } = string.Empty;
}
