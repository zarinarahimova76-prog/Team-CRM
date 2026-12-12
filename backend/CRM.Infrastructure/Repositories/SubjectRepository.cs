using CRM.Application.Authentication;
using CRM.Domain.Entities;
using CRM.Domain.Filters;
using CRM.Domain.Interfaces;
using CRM.Infrastructure.Identity;
using CRM.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Repositories;

public sealed class SubjectRepository(
    AppDbContext dbContext,
    UserManager<AppUser> userManager) : ISubjectRepository
{
    public async Task<IReadOnlyList<Subject>> GetSubjectsAsync(
        SubjectFilter filter,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        var query = ApplyAccessScope(dbContext.Subjects.AsNoTracking(), accessContext);
        if (filter.GroupId is not null)
        {
            query = query.Where(subject => subject.GroupId == filter.GroupId);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim();
            query = query.Where(subject => subject.Name.Contains(term)
                || (subject.Description != null && subject.Description.Contains(term)));
        }

        return await query
            .OrderBy(subject => subject.GroupId)
            .ThenBy(subject => subject.Name)
            .ThenBy(subject => subject.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Subject?> GetSubjectByIdAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        return ApplyAccessScope(dbContext.Subjects, accessContext)
            .SingleOrDefaultAsync(subject => subject.Id == id, cancellationToken);
    }

    public async Task<SubjectRepositoryStatus> CreateSubjectAsync(
        Subject subject,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!CanManageSubjects(accessContext, subject.TeacherUserId))
        {
            return SubjectRepositoryStatus.Forbidden;
        }

        var linkStatus = await ValidateAssignmentAsync(
            subject.TeacherUserId,
            subject.GroupId,
            cancellationToken);
        if (linkStatus != SubjectRepositoryStatus.Succeeded)
        {
            return linkStatus;
        }

        dbContext.Subjects.Add(subject);
        await dbContext.SaveChangesAsync(cancellationToken);
        return SubjectRepositoryStatus.Succeeded;
    }

    public async Task<SubjectRepositoryStatus> UpdateSubjectAsync(
        int id,
        string name,
        string? description,
        int groupId,
        Guid teacherUserId,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        var subject = await ApplyAccessScope(dbContext.Subjects, accessContext)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (subject is null)
        {
            return SubjectRepositoryStatus.NotFound;
        }

        if (!CanManageSubjects(accessContext, teacherUserId))
        {
            return SubjectRepositoryStatus.Forbidden;
        }

        var linkStatus = await ValidateAssignmentAsync(teacherUserId, groupId, cancellationToken);
        if (linkStatus != SubjectRepositoryStatus.Succeeded)
        {
            return linkStatus;
        }

        var assignmentChanged = subject.GroupId != groupId || subject.TeacherUserId != teacherUserId;
        if (assignmentChanged && await dbContext.DailyGrades.AnyAsync(grade => grade.SubjectId == id, cancellationToken))
        {
            return SubjectRepositoryStatus.HasGrades;
        }

        subject.Name = name;
        subject.Description = description;
        subject.GroupId = groupId;
        subject.TeacherUserId = teacherUserId;
        subject.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return SubjectRepositoryStatus.Succeeded;
    }

    public async Task<SubjectRepositoryStatus> DeleteSubjectAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (accessContext.Role == StudentAccessRole.Student)
        {
            return SubjectRepositoryStatus.Forbidden;
        }

        var subject = await ApplyAccessScope(dbContext.Subjects, accessContext)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (subject is null)
        {
            return SubjectRepositoryStatus.NotFound;
        }

        if (await dbContext.DailyGrades.AnyAsync(grade => grade.SubjectId == id, cancellationToken))
        {
            return SubjectRepositoryStatus.HasGrades;
        }

        dbContext.Subjects.Remove(subject);
        await dbContext.SaveChangesAsync(cancellationToken);
        return SubjectRepositoryStatus.Succeeded;
    }

    public Task<bool> GroupExistsAsync(int groupId, CancellationToken cancellationToken) =>
        dbContext.Groups.AnyAsync(group => group.Id == groupId, cancellationToken);

    public async Task<bool> TeacherExistsAsync(Guid teacherUserId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var teacher = await userManager.FindByIdAsync(teacherUserId.ToString());
        return teacher is not null && await userManager.IsInRoleAsync(teacher, RoleNames.Teacher);
    }

    public async Task<bool> IsTeacherAssignedToGroupAsync(
        Guid teacherUserId,
        int groupId,
        CancellationToken cancellationToken)
    {
        if (!await TeacherExistsAsync(teacherUserId, cancellationToken))
        {
            return false;
        }

        return await dbContext.TeacherGroups.AnyAsync(
            link => link.TeacherUserId == teacherUserId && link.GroupId == groupId,
            cancellationToken);
    }

    private async Task<SubjectRepositoryStatus> ValidateAssignmentAsync(
        Guid teacherUserId,
        int groupId,
        CancellationToken cancellationToken)
    {
        if (!await dbContext.Groups.AnyAsync(group => group.Id == groupId, cancellationToken))
        {
            return SubjectRepositoryStatus.GroupNotFound;
        }

        if (!await TeacherExistsAsync(teacherUserId, cancellationToken))
        {
            return SubjectRepositoryStatus.TeacherNotFound;
        }

        return await dbContext.TeacherGroups.AnyAsync(
            link => link.TeacherUserId == teacherUserId && link.GroupId == groupId,
            cancellationToken)
            ? SubjectRepositoryStatus.Succeeded
            : SubjectRepositoryStatus.TeacherNotAssigned;
    }

    private IQueryable<Subject> ApplyAccessScope(IQueryable<Subject> query, StudentAccessContext accessContext)
    {
        return accessContext.Role switch
        {
            StudentAccessRole.Admin => query,
            StudentAccessRole.Teacher => query.Where(subject => subject.TeacherUserId == accessContext.UserId
                && dbContext.TeacherGroups.Any(link => link.TeacherUserId == accessContext.UserId
                    && link.GroupId == subject.GroupId)),
            StudentAccessRole.Student => query.Where(subject => dbContext.Students.Any(student =>
                student.AppUserId == accessContext.UserId && student.GroupId == subject.GroupId)),
            _ => query.Where(_ => false)
        };
    }

    private static bool CanManageSubjects(StudentAccessContext accessContext, Guid requestedTeacherId) =>
        accessContext.Role == StudentAccessRole.Admin
        || (accessContext.Role == StudentAccessRole.Teacher && accessContext.UserId == requestedTeacherId);
}
