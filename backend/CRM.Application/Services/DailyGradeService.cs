using CRM.Application.DTOs.Grade;
using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Filters;
using CRM.Domain.Interfaces;

namespace CRM.Application.Services;

public sealed class DailyGradeService(IDailyGradeRepository gradeRepository) : IDailyGradeService
{
    public async Task<AssessmentOperationResult<IReadOnlyList<DailyGradeResponseDto>>> GetGradesAsync(
        DailyGradeFilter filter,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (filter.FromDate is not null && filter.ToDate is not null && filter.FromDate > filter.ToDate)
        {
            return Failure<IReadOnlyList<DailyGradeResponseDto>>(AssessmentOperationStatus.InvalidDate);
        }

        var grades = await gradeRepository.GetGradesAsync(filter, accessContext, cancellationToken);
        return AssessmentOperationResult<IReadOnlyList<DailyGradeResponseDto>>.Success(
            grades.Select(ToResponse).ToArray());
    }

    public Task<AssessmentOperationResult<IReadOnlyList<DailyGradeResponseDto>>> GetStudentGradesAsync(
        int studentId,
        DailyGradeFilter filter,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (accessContext.Role == StudentAccessRole.Student)
        {
            return Task.FromResult(Failure<IReadOnlyList<DailyGradeResponseDto>>(AssessmentOperationStatus.Forbidden));
        }

        if (studentId < 1)
        {
            return Task.FromResult(Failure<IReadOnlyList<DailyGradeResponseDto>>(AssessmentOperationStatus.StudentNotFound));
        }

        var constrainedFilter = new DailyGradeFilter
        {
            GroupId = filter.GroupId,
            SubjectId = filter.SubjectId,
            FromDate = filter.FromDate,
            ToDate = filter.ToDate,
            StudentId = studentId
        };
        return GetGradesAsync(constrainedFilter, accessContext, cancellationToken);
    }

    public async Task<AssessmentOperationResult<DailyGradeResponseDto>> CreateGradeAsync(
        CreateDailyGradeDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!CanManageGrades(accessContext.Role))
        {
            return Failure<DailyGradeResponseDto>(AssessmentOperationStatus.Forbidden);
        }

        if (request.Score is null or < 0 or > 5)
        {
            return Failure<DailyGradeResponseDto>(AssessmentOperationStatus.InvalidScore);
        }

        if (!IsAllowedSchoolDay(request.Date))
        {
            return Failure<DailyGradeResponseDto>(AssessmentOperationStatus.InvalidDate);
        }

        var grade = new DailyGrade
        {
            StudentId = request.StudentId,
            SubjectId = request.SubjectId,
            Date = request.Date,
            Score = request.Score.Value,
            Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim(),
            TeacherUserId = accessContext.Role == StudentAccessRole.Teacher ? accessContext.UserId : Guid.Empty
        };

        var status = await gradeRepository.CreateGradeAsync(grade, accessContext, cancellationToken);
        if (status != DailyGradeRepositoryStatus.Succeeded)
        {
            return Failure<DailyGradeResponseDto>(MapStatus(status));
        }

        return AssessmentOperationResult<DailyGradeResponseDto>.Success(ToResponse(grade));
    }

    public async Task<AssessmentOperationResult<DailyGradeResponseDto>> UpdateGradeAsync(
        int id,
        UpdateDailyGradeDto request,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!CanManageGrades(accessContext.Role))
        {
            return Failure<DailyGradeResponseDto>(AssessmentOperationStatus.Forbidden);
        }

        if (request.Score is null or < 0 or > 5)
        {
            return Failure<DailyGradeResponseDto>(AssessmentOperationStatus.InvalidScore);
        }

        var status = await gradeRepository.UpdateGradeAsync(
            id,
            request.Score.Value,
            string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim(),
            accessContext,
            cancellationToken);
        if (status != DailyGradeRepositoryStatus.Succeeded)
        {
            return Failure<DailyGradeResponseDto>(MapStatus(status));
        }

        var updated = await gradeRepository.GetGradeByIdAsync(id, accessContext, cancellationToken);
        return updated is null
            ? Failure<DailyGradeResponseDto>(AssessmentOperationStatus.NotFound)
            : AssessmentOperationResult<DailyGradeResponseDto>.Success(ToResponse(updated));
    }

    public async Task<AssessmentOperationResult<bool>> DeleteGradeAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (accessContext.Role != StudentAccessRole.Admin)
        {
            return Failure<bool>(AssessmentOperationStatus.Forbidden);
        }

        var status = await gradeRepository.DeleteGradeAsync(id, accessContext, cancellationToken);
        return status == DailyGradeRepositoryStatus.Succeeded
            ? AssessmentOperationResult<bool>.Success(true)
            : Failure<bool>(MapStatus(status));
    }

    private static bool IsAllowedSchoolDay(DateOnly date) =>
        date != default && date.DayOfWeek is not DayOfWeek.Sunday;

    private static bool CanManageGrades(StudentAccessRole role) =>
        role is StudentAccessRole.Admin or StudentAccessRole.Teacher;

    private static AssessmentOperationStatus MapStatus(DailyGradeRepositoryStatus status) => status switch
    {
        DailyGradeRepositoryStatus.NotFound => AssessmentOperationStatus.NotFound,
        DailyGradeRepositoryStatus.Forbidden => AssessmentOperationStatus.Forbidden,
        DailyGradeRepositoryStatus.InvalidScore => AssessmentOperationStatus.InvalidScore,
        DailyGradeRepositoryStatus.InvalidDate => AssessmentOperationStatus.InvalidDate,
        DailyGradeRepositoryStatus.StudentNotFound => AssessmentOperationStatus.StudentNotFound,
        DailyGradeRepositoryStatus.SubjectNotFound => AssessmentOperationStatus.SubjectNotFound,
        DailyGradeRepositoryStatus.StudentNotInSubjectGroup => AssessmentOperationStatus.StudentNotInSubjectGroup,
        DailyGradeRepositoryStatus.TeacherNotAssigned => AssessmentOperationStatus.TeacherNotAssigned,
        DailyGradeRepositoryStatus.Duplicate => AssessmentOperationStatus.DuplicateDailyGrade,
        _ => AssessmentOperationStatus.NotFound
    };

    private static AssessmentOperationResult<T> Failure<T>(AssessmentOperationStatus status) =>
        AssessmentOperationResult<T>.Failure(status);

    private static DailyGradeResponseDto ToResponse(DailyGrade grade) => new(
        grade.Id,
        grade.StudentId,
        grade.SubjectId,
        grade.GroupId,
        grade.TeacherUserId,
        grade.Date,
        grade.Score,
        grade.Comment,
        grade.CreatedAtUtc,
        grade.UpdatedAtUtc);
}
