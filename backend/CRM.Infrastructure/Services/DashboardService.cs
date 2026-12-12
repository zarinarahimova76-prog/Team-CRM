using CRM.Application.Dashboard;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Services;

public sealed class DashboardService(AppDbContext dbContext) : IDashboardService
{
    public async Task<DashboardResponseDto> GetDashboardAsync(CancellationToken cancellationToken)
    {
        var totalStudents = await dbContext.Students.CountAsync(cancellationToken);
        var totalGroups = await dbContext.Groups.CountAsync(cancellationToken);
        var activeGroups = await dbContext.Groups.CountAsync(group => group.IsActive, cancellationToken);
        var studentsWithoutGroup = await dbContext.Students.CountAsync(
            student => student.GroupId == 0,
            cancellationToken);

        return new DashboardResponseDto(totalStudents, totalGroups, activeGroups, studentsWithoutGroup);
    }
}
