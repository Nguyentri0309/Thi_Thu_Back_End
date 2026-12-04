using System.Security.Claims;
using GAM106.Authorization;
using GAM106.DTOs;
using GAM106.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GAM106.Controllers;

[ApiController]
[Route("api/students")]
[Authorize(Roles = RoleNames.Student)]
public class StudentController : ControllerBase
{
    private readonly StudentService _studentService;

    public StudentController(StudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet("me/class")]
    public async Task<ActionResult<StudentClassDto>> GetMyClass()
    {
        try
        {
            return Ok(await _studentService.GetMyClassAsync(StudentId));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("me/classmates")]
    public async Task<ActionResult<IReadOnlyList<ClassmateDto>>> GetClassmates()
    {
        try
        {
            return Ok(await _studentService.GetClassmatesAsync(StudentId));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    private int StudentId
    {
        get
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id))
            {
                throw new UnauthorizedAccessException();
            }

            return id;
        }
    }
}
