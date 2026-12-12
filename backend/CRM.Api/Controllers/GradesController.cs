using CRM.Application.Authentication;
using CRM.Application.DTOs.Grade;
using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Api.Controllers;

[ApiController]
[Route("api/grades")]
public sealed class GradesController(IDailyGradeService gradeService) : ControllerBase
{
    private const string AllRoles = RoleNames.Admin + "," + RoleNames.Teacher + "," + RoleNames.Student;
    private const string ManagerRoles = RoleNames.Admin + "," + RoleNames.Teacher;

    [Authorize(Roles = AllRoles)]
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<DailyGradeResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetGrades([FromQuery] DailyGradeQueryDto query, CancellationToken cancellationToken)
    {
        if (!AssessmentAccessContextFactory.TryCreate(User, out var accessContext))
        {
            return Unauthorized();
        }

        var filter = ToFilter(query);
        var result = await gradeService.GetGradesAsync(filter, accessContext, cancellationToken);
        return result.Status == AssessmentOperationStatus.Succeeded
            ? Ok(result.Value)
            : MapFailure(result.Status);
    }

    [Authorize(Roles = RoleNames.Student)]
    [HttpGet("me")]
    [ProducesResponseType<IReadOnlyList<DailyGradeResponseDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyGrades([FromQuery] DailyGradeQueryDto query, CancellationToken cancellationToken)
    {
        if (!AssessmentAccessContextFactory.TryCreate(User, out var accessContext))
        {
            return Unauthorized();
        }

        var result = await gradeService.GetGradesAsync(ToFilter(query), accessContext, cancellationToken);
        return result.Status == AssessmentOperationStatus.Succeeded
            ? Ok(result.Value)
            : MapFailure(result.Status);
    }

    [Authorize(Roles = ManagerRoles)]
    [HttpGet("students/{studentId:int}")]
    [ProducesResponseType<IReadOnlyList<DailyGradeResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStudentGrades(
        int studentId,
        [FromQuery] DailyGradeQueryDto query,
        CancellationToken cancellationToken)
    {
        if (!AssessmentAccessContextFactory.TryCreate(User, out var accessContext))
        {
            return Unauthorized();
        }

        var result = await gradeService.GetStudentGradesAsync(
            studentId,
            ToFilter(query),
            accessContext,
            cancellationToken);
        return result.Status == AssessmentOperationStatus.Succeeded
            ? Ok(result.Value)
            : MapFailure(result.Status);
    }

    [Authorize(Roles = ManagerRoles)]
    [HttpPost]
    [ProducesResponseType<DailyGradeResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateGrade(CreateDailyGradeDto request, CancellationToken cancellationToken)
    {
        if (!AssessmentAccessContextFactory.TryCreate(User, out var accessContext))
        {
            return Unauthorized();
        }

        var result = await gradeService.CreateGradeAsync(request, accessContext, cancellationToken);
        if (result.Status == AssessmentOperationStatus.Succeeded && result.Value is not null)
        {
            return CreatedAtAction(nameof(GetStudentGrades), new { studentId = result.Value.StudentId }, result.Value);
        }

        return MapFailure(result.Status);
    }

    [Authorize(Roles = ManagerRoles)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateGrade(
        int id,
        UpdateDailyGradeDto request,
        CancellationToken cancellationToken)
    {
        if (!AssessmentAccessContextFactory.TryCreate(User, out var accessContext))
        {
            return Unauthorized();
        }

        var result = await gradeService.UpdateGradeAsync(id, request, accessContext, cancellationToken);
        return result.Status == AssessmentOperationStatus.Succeeded
            ? NoContent()
            : MapFailure(result.Status);
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteGrade(int id, CancellationToken cancellationToken)
    {
        if (!AssessmentAccessContextFactory.TryCreate(User, out var accessContext))
        {
            return Unauthorized();
        }

        var result = await gradeService.DeleteGradeAsync(id, accessContext, cancellationToken);
        return result.Status == AssessmentOperationStatus.Succeeded
            ? NoContent()
            : MapFailure(result.Status);
    }

    private IActionResult MapFailure(AssessmentOperationStatus status) => status switch
    {
        AssessmentOperationStatus.Forbidden or AssessmentOperationStatus.TeacherNotAssigned => Forbid(),
        AssessmentOperationStatus.NotFound or AssessmentOperationStatus.SubjectNotFound
            or AssessmentOperationStatus.StudentNotFound or AssessmentOperationStatus.GroupNotFound => NotFound(),
        AssessmentOperationStatus.DuplicateDailyGrade => Conflict(new
        {
            message = "A grade already exists for this student, subject and date."
        }),
        AssessmentOperationStatus.StudentNotInSubjectGroup => BadRequest(new
        {
            message = "The student is not in the group assigned to this subject."
        }),
        AssessmentOperationStatus.InvalidScore => BadRequest(new { message = "Score must be an integer from 0 to 5." }),
        AssessmentOperationStatus.InvalidDate => BadRequest(new { message = "Date must be a valid Monday through Saturday." }),
        _ => BadRequest(new { error = status.ToString() })
    };

    private static DailyGradeFilter ToFilter(DailyGradeQueryDto query) => new()
    {
        GroupId = query.GroupId,
        StudentId = query.StudentId,
        SubjectId = query.SubjectId,
        FromDate = query.FromDate,
        ToDate = query.ToDate
    };
}
