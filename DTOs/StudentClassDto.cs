namespace GAM106.DTOs;

public class StudentClassDto
{
    public int ClassId { get; set; }
    public string ClassCode { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public StudentTeacherDto Teacher { get; set; } = new();
}
