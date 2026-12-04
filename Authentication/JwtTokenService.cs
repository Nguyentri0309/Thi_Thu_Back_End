using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GAM106.Authorization;
using GAM106.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GAM106.Authentication;

public class JwtTokenService
{
    private readonly JwtOptions _options;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public string CreateTeacherToken(Teacher teacher)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, teacher.TeacherId.ToString()),
            new(ClaimTypes.Role, RoleNames.Teacher),
            new(ClaimTypes.Name, teacher.FullName),
            new(ClaimTypes.Email, teacher.Email),
            new("userCode", teacher.MSGV)
        };

        return CreateToken(claims);
    }

    public string CreateStudentToken(Student student)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, student.StudentId.ToString()),
            new(ClaimTypes.Role, RoleNames.Student),
            new(ClaimTypes.Name, student.FullName),
            new(ClaimTypes.Email, student.Email),
            new("userCode", student.MSSV),
            new("classId", student.ClassId.ToString())
        };

        return CreateToken(claims);
    }

    private string CreateToken(IEnumerable<Claim> claims)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
