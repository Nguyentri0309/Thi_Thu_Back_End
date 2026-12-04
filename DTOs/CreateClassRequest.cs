using System.ComponentModel.DataAnnotations;

namespace GAM106.DTOs;

public class CreateClassRequest
{
    [Required]
    public string ClassCode { get; set; } = string.Empty;

    [Required]
    public string ClassName { get; set; } = string.Empty;
}
