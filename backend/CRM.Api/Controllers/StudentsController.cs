using System.Security.Claims;
using CRM.Application.Authentication;
using CRM.Application.DTOs.Student;
using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Filters.StudentFilter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Api.Controllers;

[ApiController]
[Route("api/students")]
public sealed class StudentsController(IAuthService authService, IStudentService studentService) : ControllerBase
{
    private const string AdminAndTeacherRoles = RoleNames.Admin + "," + RoleNames.Teacher;

    [Authorize(Roles = RoleNames.Student)]
    [HttpGet("me")]
    [ProducesResponseType<StudentProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized();
        }

        var profile = await authService.GetStudentProfileAsync(userId, cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }

    [Authorize(Roles = AdminAndTeacherRoles)]
    [HttpGet]
    [ProducesResponseType<PagedStudentsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetStudents(
        [FromQuery] StudentFilter filter,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1 || pageSize is < 1 or > 100
            || (long)(pageNumber - 1) * pageSize > int.MaxValue)
        {
            return BadRequest("Page number must be positive and page size must be between 1 and 100.");
        }

        if (!TryGetAccessContext(out var accessContext))
        {
            return Unauthorized();
        }

        var page = await studentService.GetStudentsAsync(
            filter,
            pageNumber,
            pageSize,
            accessContext,
            cancellationToken);
        return page is null ? Forbid() : Ok(page);
    }

    [Authorize(Roles = AdminAndTeacherRoles)]
    [HttpGet("{id:int}")]
    [ProducesResponseType<StudentResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStudentById(int id, CancellationToken cancellationToken)
    {
        if (!TryGetAccessContext(out var accessContext))
        {
            return Unauthorized();
        }

        var student = await studentService.GetStudentByIdAsync(id, accessContext, cancellationToken);
        return student is null ? NotFound() : Ok(student);
    }

    [Authorize(Roles = AdminAndTeacherRoles)]
    [HttpPost]
    [ProducesResponseType<StudentResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateStudent(
        CreateStudentDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetAccessContext(out var accessContext))
        {
            return Unauthorized();
        }

        var result = await studentService.CreateStudentAsync(request, accessContext, cancellationToken);
        if (result.Status == StudentOperationStatus.Succeeded && result.Value is not null)
        {
            return CreatedAtAction(nameof(GetStudentById), new { id = result.Value.Id }, result.Value);
        }

        return MapFailure(result.Status);
    }

    [Authorize(Roles = AdminAndTeacherRoles)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStudent(
        int id,
        UpdateStudentDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetAccessContext(out var accessContext))
        {
            return Unauthorized();
        }

        var result = await studentService.UpdateStudentAsync(id, request, accessContext, cancellationToken);
        return result.Status == StudentOperationStatus.Succeeded
            ? NoContent()
            : MapFailure(result.Status);
    }

    [Authorize(Roles = AdminAndTeacherRoles)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteStudent(int id, CancellationToken cancellationToken)
    {
        if (!TryGetAccessContext(out var accessContext))
        {
            return Unauthorized();
        }

        var result = await studentService.DeleteStudentAsync(id, accessContext, cancellationToken);
        return result.Status switch
        {
            StudentOperationStatus.Succeeded => NoContent(),
            _ => MapFailure(result.Status)
        };
    }

    private bool TryGetAccessContext(out StudentAccessContext accessContext)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            accessContext = default!;
            return false;
        }

        if (User.IsInRole(RoleNames.Admin))
        {
            accessContext = new StudentAccessContext(userId, StudentAccessRole.Admin);
            return true;
        }

        if (User.IsInRole(RoleNames.Teacher))
        {
            accessContext = new StudentAccessContext(userId, StudentAccessRole.Teacher);
            return true;
        }

        accessContext = default!;
        return false;
    }

    private IActionResult MapFailure(StudentOperationStatus status) => status switch
    {
        StudentOperationStatus.Forbidden => Forbid(),
        StudentOperationStatus.GroupNotFound => NotFound(new { message = "Group was not found." }),
        StudentOperationStatus.IdentityAccountLinked => Conflict(new
        {
            message = "Student cannot be deleted while an Identity account is linked."
        }),
        _ => NotFound()
    };
}
