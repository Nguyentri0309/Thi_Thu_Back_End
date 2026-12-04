using System.ComponentModel.DataAnnotations;

namespace GAM106.DTOs;

public class TransferStudentRequest
{
    [Required]
    public int TargetClassId { get; set; }
}
