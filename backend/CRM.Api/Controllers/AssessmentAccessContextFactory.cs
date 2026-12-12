using System.Security.Claims;
using CRM.Application.Authentication;
using CRM.Domain.Entities;

namespace CRM.Api.Controllers;

internal static class AssessmentAccessContextFactory
{
    public static bool TryCreate(ClaimsPrincipal principal, out StudentAccessContext accessContext)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            accessContext = default!;
            return false;
        }

        if (principal.IsInRole(RoleNames.Admin))
        {
            accessContext = new StudentAccessContext(userId, StudentAccessRole.Admin);
            return true;
        }

        if (principal.IsInRole(RoleNames.Teacher))
        {
            accessContext = new StudentAccessContext(userId, StudentAccessRole.Teacher);
            return true;
        }

        if (principal.IsInRole(RoleNames.Student))
        {
            accessContext = new StudentAccessContext(userId, StudentAccessRole.Student);
            return true;
        }

        accessContext = default!;
        return false;
    }
}
