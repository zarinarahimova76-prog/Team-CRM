using CRM.Application.Authentication;
using CRM.Domain.Entities;
using CRM.Domain.Filters;
using CRM.Domain.Interfaces;
using CRM.Infrastructure.Identity;
using CRM.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CRM.Infrastructure.Repositories;

public sealed class DailyGradeRepository(
    AppDbContext dbContext,
    UserManager<AppUser> userManager) : IDailyGradeRepository
{
    public async Task<IReadOnlyList<DailyGrade>> GetGradesAsync(
        DailyGradeFilter filter,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        var query = ApplyAccessScope(dbContext.DailyGrades.AsNoTracking(), accessContext);

        if (filter.GroupId is not null)
        {
            query = query.Where(grade => grade.GroupId == filter.GroupId);
        }

        if (filter.StudentId is not null)
        {
            query = query.Where(grade => grade.StudentId == filter.StudentId);
        }

        if (filter.SubjectId is not null)
        {
            query = query.Where(grade => grade.SubjectId == filter.SubjectId);
        }

        if (filter.FromDate is not null)
        {
            query = query.Where(grade => grade.Date >= filter.FromDate);
        }

        if (filter.ToDate is not null)
        {
            query = query.Where(grade => grade.Date <= filter.ToDate);
        }

        return await query
            .OrderByDescending(grade => grade.Date)
            .ThenBy(grade => grade.StudentId)
            .ThenBy(grade => grade.SubjectId)
            .ToListAsync(cancellationToken);
    }

    public Task<DailyGrade?> GetGradeByIdAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        return ApplyAccessScope(dbContext.DailyGrades.AsNoTracking(), accessContext)
            .SingleOrDefaultAsync(grade => grade.Id == id, cancellationToken);
    }

    public async Task<DailyGradeRepositoryStatus> CreateGradeAsync(
        DailyGrade grade,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!CanManageGrades(accessContext.Role))
        {
            return DailyGradeRepositoryStatus.Forbidden;
        }

        if (grade.Score is < 0 or > 5)
        {
            return DailyGradeRepositoryStatus.InvalidScore;
        }

        if (!IsAllowedSchoolDay(grade.Date))
        {
            return DailyGradeRepositoryStatus.InvalidDate;
        }

        var subject = await dbContext.Subjects.SingleOrDefaultAsync(
            item => item.Id == grade.SubjectId,
            cancellationToken);
        if (subject is null)
        {
            return DailyGradeRepositoryStatus.SubjectNotFound;
        }

        if (accessContext.Role == StudentAccessRole.Teacher
            && accessContext.UserId != subject.TeacherUserId)
        {
            return DailyGradeRepositoryStatus.Forbidden;
        }

        if (!await IsValidSubjectTeacherAsync(subject.TeacherUserId, subject.GroupId, cancellationToken))
        {
            return DailyGradeRepositoryStatus.TeacherNotAssigned;
        }

        var student = await dbContext.Students
            .Select(item => new { item.Id, item.GroupId })
            .SingleOrDefaultAsync(item => item.Id == grade.StudentId, cancellationToken);
        if (student is null)
        {
            return DailyGradeRepositoryStatus.StudentNotFound;
        }

        if (student.GroupId != subject.GroupId)
        {
            return DailyGradeRepositoryStatus.StudentNotInSubjectGroup;
        }

        var exists = await dbContext.DailyGrades.AnyAsync(existing =>
            existing.StudentId == grade.StudentId
            && existing.SubjectId == grade.SubjectId
            && existing.Date == grade.Date,
            cancellationToken);
        if (exists)
        {
            return DailyGradeRepositoryStatus.Duplicate;
        }

        grade.GroupId = subject.GroupId;
        grade.TeacherUserId = subject.TeacherUserId;
        grade.CreatedAtUtc = DateTime.UtcNow;
        grade.UpdatedAtUtc = grade.CreatedAtUtc;
        dbContext.DailyGrades.Add(grade);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            return DailyGradeRepositoryStatus.Duplicate;
        }

        return DailyGradeRepositoryStatus.Succeeded;
    }

    public async Task<DailyGradeRepositoryStatus> UpdateGradeAsync(
        int id,
        int score,
        string? comment,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (!CanManageGrades(accessContext.Role))
        {
            return DailyGradeRepositoryStatus.Forbidden;
        }

        if (score is < 0 or > 5)
        {
            return DailyGradeRepositoryStatus.InvalidScore;
        }

        var grade = await ApplyAccessScope(dbContext.DailyGrades, accessContext)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (grade is null)
        {
            return DailyGradeRepositoryStatus.NotFound;
        }

        grade.Score = score;
        grade.Comment = comment;
        grade.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return DailyGradeRepositoryStatus.Succeeded;
    }

    public async Task<DailyGradeRepositoryStatus> DeleteGradeAsync(
        int id,
        StudentAccessContext accessContext,
        CancellationToken cancellationToken)
    {
        if (accessContext.Role != StudentAccessRole.Admin)
        {
            return DailyGradeRepositoryStatus.Forbidden;
        }

        var grade = await ApplyAccessScope(dbContext.DailyGrades, accessContext)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (grade is null)
        {
            return DailyGradeRepositoryStatus.NotFound;
        }

        dbContext.DailyGrades.Remove(grade);
        await dbContext.SaveChangesAsync(cancellationToken);
        return DailyGradeRepositoryStatus.Succeeded;
    }

    private async Task<bool> IsValidSubjectTeacherAsync(
        Guid teacherUserId,
        int groupId,
        CancellationToken cancellationToken)
    {
        var teacher = await userManager.FindByIdAsync(teacherUserId.ToString());
        if (teacher is null || !await userManager.IsInRoleAsync(teacher, RoleNames.Teacher))
        {
            return false;
        }

        return await dbContext.TeacherGroups.AnyAsync(
            assignment => assignment.TeacherUserId == teacherUserId && assignment.GroupId == groupId,
            cancellationToken);
    }

    private IQueryable<DailyGrade> ApplyAccessScope(
        IQueryable<DailyGrade> query,
        StudentAccessContext accessContext)
    {
        return accessContext.Role switch
        {
            StudentAccessRole.Admin => query,
            StudentAccessRole.Teacher => query.Where(grade =>
                grade.TeacherUserId == accessContext.UserId
                && dbContext.TeacherGroups.Any(assignment => assignment.TeacherUserId == accessContext.UserId
                    && assignment.GroupId == grade.GroupId)),
            StudentAccessRole.Student => query.Where(grade =>
                dbContext.Students.Any(student => student.Id == grade.StudentId
                    && student.AppUserId == accessContext.UserId)),
            _ => query.Where(_ => false)
        };
    }

    private static bool IsAllowedSchoolDay(DateOnly date) =>
        date != default && date.DayOfWeek is not DayOfWeek.Sunday;

    private static bool CanManageGrades(StudentAccessRole role) =>
        role is StudentAccessRole.Admin or StudentAccessRole.Teacher;

    private static bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
}
