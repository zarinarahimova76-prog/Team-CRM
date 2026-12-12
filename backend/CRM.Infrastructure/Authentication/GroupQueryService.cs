using CRM.Application.Authentication;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Authentication;

public sealed class GroupQueryService(AppDbContext dbContext) : IGroupQueryService
{
    public async Task<IReadOnlyList<GroupSummaryResponse>> GetTeacherGroupsAsync(
        Guid teacherUserId,
        CancellationToken cancellationToken)
    {
        return await dbContext.TeacherGroups
            .Where(link => link.TeacherUserId == teacherUserId)
            .Select(link => new GroupSummaryResponse(
                link.Group!.Id,
                link.Group.Name,
                link.Group.Description,
                link.Group.IsActive))
            .OrderBy(group => group.Name)
            .ToListAsync(cancellationToken);
    }
}
