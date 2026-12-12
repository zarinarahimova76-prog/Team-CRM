using CRM.Application.DTOs.Grade;
using CRM.Application.DTOs.Subject;
using CRM.Application.Interfaces;
using CRM.Application.Authentication;
using CRM.Domain.Entities;
using CRM.Domain.Filters;
using CRM.Domain.Interfaces;

namespace CRM.Application.Services;

public sealed class SubjectService(ISubjectRepository subjectRepository) : ISubjectService
{
    public async Task<IReadOnlyList<SubjectResponseDto>> GetSubjectsAsync(
        SubjectFilter filter,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        var subjects = await subjectRepository.GetSubjectsAsync(filter, accessContext, cancellationToken);
        return subjects.Select(ToResponse).ToArray();
    }

    public async Task<SubjectResponseDto?> GetSubjectByIdAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        var subject = await subjectRepository.GetSubjectByIdAsync(id, accessContext, cancellationToken);
        return subject is null ? null : ToResponse(subject);
    }

    public async Task<AssessmentOperationResult<SubjectResponseDto>> CreateSubjectAsync(
        CreateSubjectDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (accessContext.Role == StudentAccessRole.Student)
        {
            return Failure<SubjectResponseDto>(AssessmentOperationStatus.Forbidden);
        }

        var teacherIdResult = await ResolveTeacherIdAsync(
            request.TeacherUserId,
            request.GroupId,
            accessContext,
            cancellationToken);
        if (teacherIdResult.Status != AssessmentOperationStatus.Succeeded)
        {
            return Failure<SubjectResponseDto>(teacherIdResult.Status);
        }

        var now = DateTime.UtcNow;
        var subject = new Subject
        {
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            GroupId = request.GroupId,
            TeacherUserId = teacherIdResult.Value,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        var status = await subjectRepository.CreateSubjectAsync(subject, accessContext, cancellationToken);
        if (status != SubjectRepositoryStatus.Succeeded)
        {
            return Failure<SubjectResponseDto>(MapStatus(status));
        }

        return AssessmentOperationResult<SubjectResponseDto>.Success(ToResponse(subject));
    }

    public async Task<AssessmentOperationResult<SubjectResponseDto>> UpdateSubjectAsync(
        int id,
        UpdateSubjectDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (accessContext.Role == StudentAccessRole.Student)
        {
            return Failure<SubjectResponseDto>(AssessmentOperationStatus.Forbidden);
        }

        var existing = await subjectRepository.GetSubjectByIdAsync(id, accessContext, cancellationToken);
        if (existing is null)
        {
            return Failure<SubjectResponseDto>(AssessmentOperationStatus.NotFound);
        }

        var requestedTeacherId = accessContext.Role == StudentAccessRole.Admin
            ? request.TeacherUserId ?? existing.TeacherUserId
            : accessContext.UserId;
        if (accessContext.Role == StudentAccessRole.Teacher
            && request.TeacherUserId is not null
            && request.TeacherUserId != accessContext.UserId)
        {
            return Failure<SubjectResponseDto>(AssessmentOperationStatus.Forbidden);
        }

        var teacherIdResult = await ResolveTeacherIdAsync(
            requestedTeacherId,
            request.GroupId,
            accessContext,
            cancellationToken);
        if (teacherIdResult.Status != AssessmentOperationStatus.Succeeded)
        {
            return Failure<SubjectResponseDto>(teacherIdResult.Status);
        }

        var status = await subjectRepository.UpdateSubjectAsync(
            id,
            request.Name.Trim(),
            string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            request.GroupId,
            teacherIdResult.Value,
            accessContext,
            cancellationToken);
        if (status != SubjectRepositoryStatus.Succeeded)
        {
            return Failure<SubjectResponseDto>(MapStatus(status));
        }

        var updated = await subjectRepository.GetSubjectByIdAsync(id, accessContext, cancellationToken);
        return updated is null
            ? Failure<SubjectResponseDto>(AssessmentOperationStatus.NotFound)
            : AssessmentOperationResult<SubjectResponseDto>.Success(ToResponse(updated));
    }

    public async Task<AssessmentOperationResult<bool>> DeleteSubjectAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (accessContext.Role == StudentAccessRole.Student)
        {
            return Failure<bool>(AssessmentOperationStatus.Forbidden);
        }

        var status = await subjectRepository.DeleteSubjectAsync(id, accessContext, cancellationToken);
        return status == SubjectRepositoryStatus.Succeeded
            ? AssessmentOperationResult<bool>.Success(true)
            : Failure<bool>(MapStatus(status));
    }

    private async Task<(AssessmentOperationStatus Status, Guid Value)> ResolveTeacherIdAsync(
        Guid? requestedTeacherId,
        int groupId,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        var teacherId = accessContext.Role == StudentAccessRole.Teacher
            ? accessContext.UserId
            : requestedTeacherId.GetValueOrDefault();

        if (accessContext.Role == StudentAccessRole.Teacher
            && requestedTeacherId is not null
            && requestedTeacherId != accessContext.UserId)
        {
            return (AssessmentOperationStatus.Forbidden, Guid.Empty);
        }

        if (teacherId == Guid.Empty
            || !await subjectRepository.TeacherExistsAsync(teacherId, cancellationToken))
        {
            return (AssessmentOperationStatus.TeacherNotFound, Guid.Empty);
        }

        if (!await subjectRepository.GroupExistsAsync(groupId, cancellationToken))
        {
            return (AssessmentOperationStatus.GroupNotFound, Guid.Empty);
        }

        if (!await subjectRepository.IsTeacherAssignedToGroupAsync(teacherId, groupId, cancellationToken))
        {
            return (AssessmentOperationStatus.TeacherNotAssigned, Guid.Empty);
        }

        return (AssessmentOperationStatus.Succeeded, teacherId);
    }

    private static AssessmentOperationStatus MapStatus(SubjectRepositoryStatus status) => status switch
    {
        SubjectRepositoryStatus.NotFound => AssessmentOperationStatus.NotFound,
        SubjectRepositoryStatus.Forbidden => AssessmentOperationStatus.Forbidden,
        SubjectRepositoryStatus.GroupNotFound => AssessmentOperationStatus.GroupNotFound,
        SubjectRepositoryStatus.TeacherNotFound => AssessmentOperationStatus.TeacherNotFound,
        SubjectRepositoryStatus.TeacherNotAssigned => AssessmentOperationStatus.TeacherNotAssigned,
        SubjectRepositoryStatus.HasGrades => AssessmentOperationStatus.SubjectHasGrades,
        _ => AssessmentOperationStatus.NotFound
    };

    private static AssessmentOperationResult<T> Failure<T>(AssessmentOperationStatus status) =>
        AssessmentOperationResult<T>.Failure(status);

    private static SubjectResponseDto ToResponse(Subject subject) => new(
        subject.Id,
        subject.Name,
        subject.Description,
        subject.GroupId,
        subject.TeacherUserId,
        subject.CreatedAtUtc,
        subject.UpdatedAtUtc);
}
