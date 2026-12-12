using CRM.Domain.Entities;
using CRM.Domain.Filters;

namespace CRM.Domain.Interfaces;

public enum SubjectRepositoryStatus
{
    Succeeded,
    NotFound,
    Forbidden,
    GroupNotFound,
    TeacherNotFound,
    TeacherNotAssigned,
    HasGrades
}

public interface ISubjectRepository
{
    Task<IReadOnlyList<Subject>> GetSubjectsAsync(
        SubjectFilter filter,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<Subject?> GetSubjectByIdAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<SubjectRepositoryStatus> CreateSubjectAsync(
        Subject subject,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<SubjectRepositoryStatus> UpdateSubjectAsync(
        int id,
        string name,
        string? description,
        int groupId,
        Guid teacherUserId,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<SubjectRepositoryStatus> DeleteSubjectAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<bool> GroupExistsAsync(int groupId, CancellationToken cancellationToken);

    Task<bool> TeacherExistsAsync(Guid teacherUserId, CancellationToken cancellationToken);

    Task<bool> IsTeacherAssignedToGroupAsync(
        Guid teacherUserId,
        int groupId,
        CancellationToken cancellationToken);
}
