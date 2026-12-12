using System.ComponentModel.DataAnnotations;

namespace CRM.Application.DTOs.Grade;

public sealed class CreateDailyGradeDto
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; init; }

    [Range(1, int.MaxValue)]
    public int SubjectId { get; init; }

    public DateOnly Date { get; init; }

    [Required, Range(0, 5)]
    public int? Score { get; init; }

    [StringLength(2000)]
    public string? Comment { get; init; }
}

public sealed class UpdateDailyGradeDto
{
    [Required, Range(0, 5)]
    public int? Score { get; init; }

    [StringLength(2000)]
    public string? Comment { get; init; }
}

public sealed class DailyGradeQueryDto
{
    public int? GroupId { get; init; }

    public int? StudentId { get; init; }

    public int? SubjectId { get; init; }

    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }
}

public sealed record DailyGradeResponseDto(
    int Id,
    int StudentId,
    int SubjectId,
    int GroupId,
    Guid TeacherUserId,
    DateOnly Date,
    int Score,
    string? Comment,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

public enum AssessmentOperationStatus
{
    Succeeded,
    NotFound,
    Forbidden,
    InvalidScore,
    InvalidDate,
    GroupNotFound,
    TeacherNotFound,
    TeacherNotAssigned,
    StudentNotFound,
    StudentNotInSubjectGroup,
    SubjectNotFound,
    DuplicateDailyGrade,
    SubjectHasGrades
}

public sealed record AssessmentOperationResult<T>(AssessmentOperationStatus Status, T? Value)
{
    public static AssessmentOperationResult<T> Success(T value) =>
        new(AssessmentOperationStatus.Succeeded, value);

    public static AssessmentOperationResult<T> Failure(AssessmentOperationStatus status) =>
        new(status, default);
}
