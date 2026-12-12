using CRM.Application.Authentication;
using CRM.Application.DTOs.Grade;
using CRM.Application.DTOs.Subject;
using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Api.Controllers;

[ApiController]
[Route("api/subjects")]
public sealed class SubjectsController(ISubjectService subjectService) : ControllerBase
{
    private const string AllRoles = RoleNames.Admin + "," + RoleNames.Teacher + "," + RoleNames.Student;
    private const string ManagerRoles = RoleNames.Admin + "," + RoleNames.Teacher;

    [Authorize(Roles = AllRoles)]
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SubjectResponseDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubjects([FromQuery] SubjectQueryDto query, CancellationToken cancellationToken)
    {
        if (!AssessmentAccessContextFactory.TryCreate(User, out var accessContext))
        {
            return Unauthorized();
        }

        var filter = new SubjectFilter { SearchTerm = query.SearchTerm, GroupId = query.GroupId };
        var subjects = await subjectService.GetSubjectsAsync(filter, accessContext, cancellationToken);
        return Ok(subjects);
    }

    [Authorize(Roles = AllRoles)]
    [HttpGet("{id:int}")]
    [ProducesResponseType<SubjectResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSubject(int id, CancellationToken cancellationToken)
    {
        if (!AssessmentAccessContextFactory.TryCreate(User, out var accessContext))
        {
            return Unauthorized();
        }

        var subject = await subjectService.GetSubjectByIdAsync(id, accessContext, cancellationToken);
        return subject is null ? NotFound() : Ok(subject);
    }

    [Authorize(Roles = ManagerRoles)]
    [HttpPost]
    [ProducesResponseType<SubjectResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateSubject(CreateSubjectDto request, CancellationToken cancellationToken)
    {
        if (!AssessmentAccessContextFactory.TryCreate(User, out var accessContext))
        {
            return Unauthorized();
        }

        var result = await subjectService.CreateSubjectAsync(request, accessContext, cancellationToken);
        if (result.Status == AssessmentOperationStatus.Succeeded && result.Value is not null)
        {
            return CreatedAtAction(nameof(GetSubject), new { id = result.Value.Id }, result.Value);
        }

        return MapFailure(result.Status);
    }

    [Authorize(Roles = ManagerRoles)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateSubject(
        int id,
        UpdateSubjectDto request,
        CancellationToken cancellationToken)
    {
        if (!AssessmentAccessContextFactory.TryCreate(User, out var accessContext))
        {
            return Unauthorized();
        }

        var result = await subjectService.UpdateSubjectAsync(id, request, accessContext, cancellationToken);
        return result.Status == AssessmentOperationStatus.Succeeded
            ? NoContent()
            : MapFailure(result.Status);
    }

    [Authorize(Roles = ManagerRoles)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteSubject(int id, CancellationToken cancellationToken)
    {
        if (!AssessmentAccessContextFactory.TryCreate(User, out var accessContext))
        {
            return Unauthorized();
        }

        var result = await subjectService.DeleteSubjectAsync(id, accessContext, cancellationToken);
        return result.Status == AssessmentOperationStatus.Succeeded
            ? NoContent()
            : MapFailure(result.Status);
    }

    private IActionResult MapFailure(AssessmentOperationStatus status) => status switch
    {
        AssessmentOperationStatus.Forbidden or AssessmentOperationStatus.TeacherNotAssigned => Forbid(),
        AssessmentOperationStatus.GroupNotFound or AssessmentOperationStatus.TeacherNotFound
            or AssessmentOperationStatus.NotFound => NotFound(),
        AssessmentOperationStatus.SubjectHasGrades => Conflict(new
        {
            message = "The subject cannot be deleted or reassigned while it has daily grades."
        }),
        _ => BadRequest(new { error = status.ToString() })
    };
}
