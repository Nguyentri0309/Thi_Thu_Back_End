using System.ComponentModel.DataAnnotations;

namespace GAM106.DTOs;

public class UpdateClassRequest
{
    [Required]
    public string ClassName { get; set; } = string.Empty;
}
