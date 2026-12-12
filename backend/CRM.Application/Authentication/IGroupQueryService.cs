namespace CRM.Application.Authentication;

public interface IGroupQueryService
{
    Task<IReadOnlyList<GroupSummaryResponse>> GetTeacherGroupsAsync(Guid teacherUserId, CancellationToken cancellationToken);
}
