using CRM.Domain.Entities;
using CRM.Domain.Filters;

namespace CRM.Domain.Interfaces;

public enum DailyGradeRepositoryStatus
{
    Succeeded,
    NotFound,
    Forbidden,
    InvalidScore,
    InvalidDate,
    StudentNotFound,
    SubjectNotFound,
    StudentNotInSubjectGroup,
    TeacherNotAssigned,
    Duplicate
}

public interface IDailyGradeRepository
{
    Task<IReadOnlyList<DailyGrade>> GetGradesAsync(
        DailyGradeFilter filter,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<DailyGrade?> GetGradeByIdAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<DailyGradeRepositoryStatus> CreateGradeAsync(
        DailyGrade grade,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<DailyGradeRepositoryStatus> UpdateGradeAsync(
        int id,
        int score,
        string? comment,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<DailyGradeRepositoryStatus> DeleteGradeAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

}
