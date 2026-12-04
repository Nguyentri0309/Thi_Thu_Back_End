using GAM106.Authentication;
using GAM106.Authorization;
using System.Security.Claims;
using GAM106.Data;
using GAM106.Models;
using GAM106.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GAM106.Controllers;

[ApiController]
[Route("api/auth")]
[Authorize]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly PasswordHashingService _passwordHashing;
    private readonly JwtTokenService _jwtTokenService;
    private readonly JwtOptions _jwtOptions;

    public AuthController(
        AppDbContext db,
        PasswordHashingService passwordHashing,
        JwtTokenService jwtTokenService,
        IOptions<JwtOptions> jwtOptions)
    {
        _db = db;
        _passwordHashing = passwordHashing;
        _jwtTokenService = jwtTokenService;
        _jwtOptions = jwtOptions.Value;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthUserDto>> Login(LoginRequest request)
    {
        string token;
        AuthUserDto user;

        if (string.Equals(request.AccountType, RoleNames.Teacher, StringComparison.OrdinalIgnoreCase))
        {
            var teacher = await _db.Teachers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MSGV == request.Username);

            if (teacher is null || !_passwordHashing.VerifyPassword(teacher.PasswordHash, request.Password))
            {
                return Unauthorized("Sai thong tin dang nhap.");
            }

            token = _jwtTokenService.CreateTeacherToken(teacher);
            user = new AuthUserDto
            {
                Id = teacher.TeacherId,
                AccountType = RoleNames.Teacher,
                UserCode = teacher.MSGV,
                FullName = teacher.FullName,
                Email = teacher.Email
            };
        }
        else if (string.Equals(request.AccountType, RoleNames.Student, StringComparison.OrdinalIgnoreCase))
        {
            var student = await _db.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MSSV == request.Username);

            if (student is null || !_passwordHashing.VerifyPassword(student.PasswordHash, request.Password))
            {
                return Unauthorized("Sai thong tin dang nhap.");
            }

            token = _jwtTokenService.CreateStudentToken(student);
            user = new AuthUserDto
            {
                Id = student.StudentId,
                AccountType = RoleNames.Student,
                UserCode = student.MSSV,
                FullName = student.FullName,
                Email = student.Email,
                ClassId = student.ClassId
            };
        }
        else
        {
            return BadRequest("AccountType phai la Teacher hoac Student.");
        }

        Response.Cookies.Append(AuthCookieNames.AccessToken, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
            Expires = DateTimeOffset.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes)
        });

        return Ok(user);
    }

    [HttpGet("me")]
    public async Task<ActionResult<AuthUserDto>> Me()
    {
        if (!TryGetUserId(out int userId))
        {
            return Unauthorized();
        }

        if (User.IsInRole(RoleNames.Teacher))
        {
            var teacher = await _db.Teachers.AsNoTracking().FirstOrDefaultAsync(x => x.TeacherId == userId);
            if (teacher is null) return Unauthorized();

            return Ok(new AuthUserDto
            {
                Id = teacher.TeacherId,
                AccountType = RoleNames.Teacher,
                UserCode = teacher.MSGV,
                FullName = teacher.FullName,
                Email = teacher.Email
            });
        }

        if (User.IsInRole(RoleNames.Student))
        {
            var student = await _db.Students.AsNoTracking().FirstOrDefaultAsync(x => x.StudentId == userId);
            if (student is null) return Unauthorized();

            return Ok(new AuthUserDto
            {
                Id = student.StudentId,
                AccountType = RoleNames.Student,
                UserCode = student.MSSV,
                FullName = student.FullName,
                Email = student.Email,
                ClassId = student.ClassId
            });
        }

        return Unauthorized();
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        if (!TryGetUserId(out int userId))
        {
            return Unauthorized();
        }

        if (User.IsInRole(RoleNames.Teacher))
        {
            var teacher = await _db.Teachers.FirstOrDefaultAsync(x => x.TeacherId == userId);
            if (teacher is null) return Unauthorized();
            if (!_passwordHashing.VerifyPassword(teacher.PasswordHash, request.CurrentPassword))
            {
                return Unauthorized("Mat khau hien tai khong dung.");
            }

            teacher.PasswordHash = _passwordHashing.HashPassword(request.NewPassword);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        if (User.IsInRole(RoleNames.Student))
        {
            var student = await _db.Students.FirstOrDefaultAsync(x => x.StudentId == userId);
            if (student is null) return Unauthorized();
            if (!_passwordHashing.VerifyPassword(student.PasswordHash, request.CurrentPassword))
            {
                return Unauthorized("Mat khau hien tai khong dung.");
            }

            student.PasswordHash = _passwordHashing.HashPassword(request.NewPassword);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return Unauthorized();
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(AuthCookieNames.AccessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/"
        });

        return NoContent();
    }

    private bool TryGetUserId(out int userId)
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
    }
}
