using GAM106.Authentication;
using GAM106.Data;
using GAM106.DTOs;
using GAM106.Models;
using Microsoft.EntityFrameworkCore;

namespace GAM106.Services;

public class TeacherService
{
    private readonly AppDbContext _db;
    private readonly PasswordHashingService _passwordHashing;

    public TeacherService(AppDbContext db, PasswordHashingService passwordHashing)
    {
        _db = db;
        _passwordHashing = passwordHashing;
    }

    public async Task<IReadOnlyList<ClassDto>> GetClassesAsync(int teacherId)
    {
        return await _db.Classes
            .AsNoTracking()
            .Where(x => x.TeacherId == teacherId)
            .OrderBy(x => x.ClassCode)
            .Select(x => new ClassDto
            {
                ClassId = x.ClassId,
                ClassCode = x.ClassCode,
                ClassName = x.ClassName,
                TeacherId = x.TeacherId,
                StudentCount = x.Students.Count
            })
            .ToListAsync();
    }

    public async Task<ClassDto> CreateClassAsync(int teacherId, CreateClassRequest request)
    {
        if (await _db.Classes.AnyAsync(x => x.ClassCode == request.ClassCode))
        {
            throw new InvalidOperationException("ClassCode da ton tai.");
        }

        var classEntity = new Class
        {
            ClassCode = request.ClassCode,
            ClassName = request.ClassName,
            TeacherId = teacherId
        };

        _db.Classes.Add(classEntity);
        await _db.SaveChangesAsync();

        return new ClassDto
        {
            ClassId = classEntity.ClassId,
            ClassCode = classEntity.ClassCode,
            ClassName = classEntity.ClassName,
            TeacherId = classEntity.TeacherId,
            StudentCount = 0
        };
    }

    public async Task<ClassDto> UpdateClassNameAsync(int teacherId, int classId, UpdateClassRequest request)
    {
        var classEntity = await GetOwnedClassAsync(teacherId, classId, tracking: true);
        classEntity.ClassName = request.ClassName;
        await _db.SaveChangesAsync();

        return new ClassDto
        {
            ClassId = classEntity.ClassId,
            ClassCode = classEntity.ClassCode,
            ClassName = classEntity.ClassName,
            TeacherId = classEntity.TeacherId,
            StudentCount = await _db.Students.CountAsync(x => x.ClassId == classEntity.ClassId)
        };
    }

    public async Task DeleteClassAsync(int teacherId, int classId)
    {
        var classEntity = await _db.Classes
            .Include(x => x.Students)
            .FirstOrDefaultAsync(x => x.ClassId == classId && x.TeacherId == teacherId)
            ?? throw new KeyNotFoundException();

        if (classEntity.Students.Count > 0)
        {
            throw new InvalidOperationException("Khong xoa lop khi con sinh vien.");
        }

        _db.Classes.Remove(classEntity);
        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<StudentDto>> GetStudentsAsync(int teacherId, int classId, string? search)
    {
        await GetOwnedClassAsync(teacherId, classId, tracking: false);

        var query = _db.Students
            .AsNoTracking()
            .Where(x => x.ClassId == classId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string keyword = search.Trim();
            query = query.Where(x => x.MSSV.Contains(keyword) || x.FullName.Contains(keyword));
        }

        return await query
            .OrderBy(x => x.MSSV)
            .Select(x => new StudentDto
            {
                StudentId = x.StudentId,
                MSSV = x.MSSV,
                FullName = x.FullName,
                DateOfBirth = x.DateOfBirth,
                Email = x.Email,
                ClassId = x.ClassId
            })
            .ToListAsync();
    }

    public async Task<StudentDto> CreateStudentAsync(int teacherId, int classId, CreateStudentRequest request)
    {
        await GetOwnedClassAsync(teacherId, classId, tracking: false);

        if (await _db.Students.AnyAsync(x => x.MSSV == request.MSSV))
        {
            throw new InvalidOperationException("MSSV da ton tai.");
        }

        var student = new Student
        {
            MSSV = request.MSSV,
            FullName = request.FullName,
            DateOfBirth = request.DateOfBirth,
            Email = request.Email,
            PasswordHash = _passwordHashing.HashPassword(PasswordHashingService.DefaultPassword),
            ClassId = classId
        };

        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        return ToDto(student);
    }

    public async Task<StudentDto> UpdateStudentAsync(int teacherId, int studentId, UpdateStudentRequest request)
    {
        var student = await GetOwnedStudentAsync(teacherId, studentId);
        student.FullName = request.FullName;
        student.DateOfBirth = request.DateOfBirth;
        student.Email = request.Email;
        await _db.SaveChangesAsync();

        return ToDto(student);
    }

    public async Task<StudentDto> TransferStudentAsync(int teacherId, int studentId, int targetClassId)
    {
        var student = await GetOwnedStudentAsync(teacherId, studentId);
        await GetOwnedClassAsync(teacherId, targetClassId, tracking: false);

        if (student.ClassId == targetClassId)
        {
            throw new InvalidOperationException("Sinh vien da o lop dich.");
        }

        student.ClassId = targetClassId;
        await _db.SaveChangesAsync();

        return ToDto(student);
    }

    public async Task DeleteStudentAsync(int teacherId, int studentId)
    {
        var student = await GetOwnedStudentAsync(teacherId, studentId);
        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
    }

    public async Task ResetStudentPasswordAsync(int teacherId, int studentId)
    {
        var student = await GetOwnedStudentAsync(teacherId, studentId);
        student.PasswordHash = _passwordHashing.HashPassword(PasswordHashingService.DefaultPassword);
        await _db.SaveChangesAsync();
    }

    private async Task<Class> GetOwnedClassAsync(int teacherId, int classId, bool tracking)
    {
        IQueryable<Class> query = _db.Classes;
        if (!tracking) query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(x => x.ClassId == classId && x.TeacherId == teacherId)
            ?? throw new KeyNotFoundException();
    }

    private async Task<Student> GetOwnedStudentAsync(int teacherId, int studentId)
    {
        return await _db.Students
            .Include(x => x.Class)
            .FirstOrDefaultAsync(x => x.StudentId == studentId && x.Class.TeacherId == teacherId)
            ?? throw new KeyNotFoundException();
    }

    private static StudentDto ToDto(Student student) => new()
    {
        StudentId = student.StudentId,
        MSSV = student.MSSV,
        FullName = student.FullName,
        DateOfBirth = student.DateOfBirth,
        Email = student.Email,
        ClassId = student.ClassId
    };
}
