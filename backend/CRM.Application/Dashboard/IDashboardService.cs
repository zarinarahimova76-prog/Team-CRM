namespace CRM.Application.Dashboard;

public interface IDashboardService
{
    Task<DashboardResponseDto> GetDashboardAsync(CancellationToken cancellationToken);
}
