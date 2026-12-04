using GAM106.Data;
using GAM106.DTOs;
using Microsoft.EntityFrameworkCore;

namespace GAM106.Services;

public class StudentService
{
    private readonly AppDbContext _db;

    public StudentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<StudentClassDto> GetMyClassAsync(int studentId)
    {
        return await _db.Students
            .AsNoTracking()
            .Where(x => x.StudentId == studentId)
            .Include(x => x.Class)
            .ThenInclude(x => x.Teacher)
            .Select(x => new StudentClassDto
            {
                ClassId = x.Class.ClassId,
                ClassCode = x.Class.ClassCode,
                ClassName = x.Class.ClassName,
                Teacher = new StudentTeacherDto
                {
                    TeacherId = x.Class.Teacher.TeacherId,
                    MSGV = x.Class.Teacher.MSGV,
                    FullName = x.Class.Teacher.FullName,
                    Email = x.Class.Teacher.Email
                }
            })
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException();
    }

    public async Task<IReadOnlyList<ClassmateDto>> GetClassmatesAsync(int studentId)
    {
        var student = await _db.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.StudentId == studentId)
            ?? throw new KeyNotFoundException();

        return await _db.Students
            .AsNoTracking()
            .Where(x => x.ClassId == student.ClassId)
            .OrderBy(x => x.MSSV)
            .Select(x => new ClassmateDto
            {
                MSSV = x.MSSV,
                FullName = x.FullName
            })
            .ToListAsync();
    }
}
