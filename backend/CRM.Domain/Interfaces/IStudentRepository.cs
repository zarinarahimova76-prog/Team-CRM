using CRM.Domain.Entities;
using CRM.Domain.Filters.StudentFilter;

namespace CRM.Domain.Interfaces;

public interface IStudentRepository
{
    Task<(IReadOnlyList<Students> Students, int TotalCount)> GetStudentsAsync(
        StudentFilter filter,
        int pageNumber,
        int pageSize,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<Students?> GetStudentByIdAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);

    Task<bool> GroupExistsAsync(int groupId, CancellationToken cancellationToken);

    Task<bool> TeacherHasGroupAsync(Guid teacherUserId, int groupId, CancellationToken cancellationToken);

    Task AddStudentAsync(Students student, CancellationToken cancellationToken);

    Task SaveStudentAsync(Students student, CancellationToken cancellationToken);

    Task<StudentMutationStatus> DeleteStudentAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken);
}
