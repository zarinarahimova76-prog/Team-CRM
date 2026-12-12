using System.Security.Claims;
using CRM.Application.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Api.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Teacher)]
[Route("api/groups")]
public sealed class GroupsController(IGroupQueryService groupQueryService) : ControllerBase
{
    [HttpGet("mine")]
    [ProducesResponseType<IReadOnlyList<GroupSummaryResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Mine(CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var teacherUserId))
        {
            return Unauthorized();
        }

        var groups = await groupQueryService.GetTeacherGroupsAsync(teacherUserId, cancellationToken);
        return Ok(groups);
    }
}
