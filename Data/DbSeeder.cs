using GAM106.Authentication;
using GAM106.Models;
using Microsoft.EntityFrameworkCore;

namespace GAM106.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, PasswordHashingService passwordHashing)
    {
        if (await db.Teachers.AnyAsync() || await db.Classes.AnyAsync() || await db.Students.AnyAsync())
        {
            return;
        }

        string passwordHash = passwordHashing.HashPassword(PasswordHashingService.DefaultPassword);

        var teachers = new List<Teacher>
        {
            new() { MSGV = "GV001", FullName = "Nguyen Van An", Email = "gv001@gam106.local", PasswordHash = passwordHash },
            new() { MSGV = "GV002", FullName = "Tran Thi Binh", Email = "gv002@gam106.local", PasswordHash = passwordHash }
        };

        db.Teachers.AddRange(teachers);
        await db.SaveChangesAsync();

        var classes = new List<Class>
        {
            new() { ClassCode = "GAM106-01", ClassName = "GAM106 Kha 1", TeacherId = teachers[0].TeacherId },
            new() { ClassCode = "GAM106-02", ClassName = "GAM106 Kha 2", TeacherId = teachers[0].TeacherId },
            new() { ClassCode = "GAM106-03", ClassName = "GAM106 Kha 3", TeacherId = teachers[1].TeacherId }
        };

        db.Classes.AddRange(classes);
        await db.SaveChangesAsync();

        var students = Enumerable.Range(1, 10).Select(i => new Student
        {
            MSSV = $"SV{i:000}",
            FullName = $"Sinh vien {i:00}",
            DateOfBirth = new DateOnly(2003, 1, i),
            Email = $"sv{i:000}@gam106.local",
            PasswordHash = passwordHash,
            ClassId = classes[(i - 1) % classes.Count].ClassId
        }).ToList();

        db.Students.AddRange(students);
        await db.SaveChangesAsync();
    }
}
