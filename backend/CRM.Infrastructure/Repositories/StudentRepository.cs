using CRM.Domain.Entities;
using CRM.Domain.Filters.StudentFilter;
using CRM.Domain.Interfaces;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Repositories;

public sealed class StudentRepository(AppDbContext dbContext) : IStudentRepository
{
    public async Task<(IReadOnlyList<Students> Students, int TotalCount)> GetStudentsAsync(
        StudentFilter filter,
        int pageNumber,
        int pageSize,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        var query = ApplyAccessScope(dbContext.Students.AsNoTracking(), accessContext);
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var searchTerm = filter.SearchTerm.Trim();
            query = query.Where(student =>
                student.FirstName.Contains(searchTerm)
                || student.LastName.Contains(searchTerm)
                || student.Phone.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var students = await query
            .OrderBy(student => student.LastName)
            .ThenBy(student => student.FirstName)
            .ThenBy(student => student.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (students, totalCount);
    }

    public Task<Students?> GetStudentByIdAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        return ApplyAccessScope(dbContext.Students, accessContext)
            .SingleOrDefaultAsync(student => student.Id == id, cancellationToken);
    }

    public Task<bool> GroupExistsAsync(int groupId, CancellationToken cancellationToken)
    {
        return dbContext.Groups.AnyAsync(group => group.Id == groupId, cancellationToken);
    }

    public Task<bool> TeacherHasGroupAsync(
        Guid teacherUserId,
        int groupId,
        CancellationToken cancellationToken)
    {
        return dbContext.TeacherGroups.AnyAsync(
            assignment => assignment.TeacherUserId == teacherUserId && assignment.GroupId == groupId,
            cancellationToken);
    }

    public async Task AddStudentAsync(Students student, CancellationToken cancellationToken)
    {
        dbContext.Students.Add(student);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task SaveStudentAsync(Students student, CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<StudentMutationStatus> DeleteStudentAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!CanManageStudents(accessContext.Role))
        {
            return StudentMutationStatus.Forbidden;
        }

        var student = await ApplyAccessScope(dbContext.Students, accessContext)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (student is null)
        {
            return StudentMutationStatus.NotFound;
        }

        if (student.AppUserId is not null)
        {
            return StudentMutationStatus.IdentityAccountLinked;
        }

        dbContext.Students.Remove(student);
        await dbContext.SaveChangesAsync(cancellationToken);
        return StudentMutationStatus.Succeeded;
    }

    private IQueryable<Students> ApplyAccessScope(IQueryable<Students> query, StudentAccessContext accessContext)
    {
        return accessContext.Role switch
        {
            StudentAccessRole.Admin => query,
            StudentAccessRole.Teacher => query.Where(student => dbContext.TeacherGroups.Any(assignment =>
                assignment.TeacherUserId == accessContext.UserId && assignment.GroupId == student.GroupId)),
            StudentAccessRole.Student => query.Where(student => student.AppUserId == accessContext.UserId),
            _ => query.Where(_ => false)
        };
    }

    private static bool CanManageStudents(StudentAccessRole role) =>
        role is StudentAccessRole.Admin or StudentAccessRole.Teacher;
}
