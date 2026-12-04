using System.Security.Claims;
using GAM106.Authorization;
using GAM106.DTOs;
using GAM106.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GAM106.Controllers;

[ApiController]
[Route("api/teachers")]
[Authorize(Roles = RoleNames.Teacher)]
public class TeacherController : ControllerBase
{
    private readonly TeacherService _teacherService;

    public TeacherController(TeacherService teacherService)
    {
        _teacherService = teacherService;
    }

    [HttpGet("me/classes")]
    public async Task<ActionResult<IReadOnlyList<ClassDto>>> GetMyClasses()
    {
        return Ok(await _teacherService.GetClassesAsync(TeacherId));
    }

    [HttpPost("me/classes")]
    public async Task<ActionResult<ClassDto>> CreateClass(CreateClassRequest request)
    {
        try
        {
            var result = await _teacherService.CreateClassAsync(TeacherId, request);
            return CreatedAtAction(nameof(GetMyClasses), result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPut("me/classes/{classId:int}")]
    public async Task<ActionResult<ClassDto>> UpdateClassName(int classId, UpdateClassRequest request)
    {
        try
        {
            return Ok(await _teacherService.UpdateClassNameAsync(TeacherId, classId, request));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("me/classes/{classId:int}")]
    public async Task<IActionResult> DeleteClass(int classId)
    {
        try
        {
            await _teacherService.DeleteClassAsync(TeacherId, classId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet("me/classes/{classId:int}/students")]
    public async Task<ActionResult<IReadOnlyList<StudentDto>>> GetStudents(int classId, [FromQuery] string? search)
    {
        try
        {
            return Ok(await _teacherService.GetStudentsAsync(TeacherId, classId, search));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("me/classes/{classId:int}/students")]
    public async Task<ActionResult<StudentDto>> CreateStudent(int classId, CreateStudentRequest request)
    {
        try
        {
            var result = await _teacherService.CreateStudentAsync(TeacherId, classId, request);
            return CreatedAtAction(nameof(GetStudents), new { classId }, result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPut("me/students/{studentId:int}")]
    public async Task<ActionResult<StudentDto>> UpdateStudent(int studentId, UpdateStudentRequest request)
    {
        try
        {
            return Ok(await _teacherService.UpdateStudentAsync(TeacherId, studentId, request));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("me/students/{studentId:int}/transfer")]
    public async Task<ActionResult<StudentDto>> TransferStudent(int studentId, TransferStudentRequest request)
    {
        try
        {
            return Ok(await _teacherService.TransferStudentAsync(TeacherId, studentId, request.TargetClassId));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("me/students/{studentId:int}")]
    public async Task<IActionResult> DeleteStudent(int studentId)
    {
        try
        {
            await _teacherService.DeleteStudentAsync(TeacherId, studentId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("me/students/{studentId:int}/reset-password")]
    public async Task<IActionResult> ResetStudentPassword(int studentId)
    {
        try
        {
            await _teacherService.ResetStudentPasswordAsync(TeacherId, studentId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    private int TeacherId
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
