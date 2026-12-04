namespace GAM106.DTOs;

public class ClassDto
{
    public int ClassId { get; set; }
    public string ClassCode { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public int TeacherId { get; set; }
    public int StudentCount { get; set; }
}
