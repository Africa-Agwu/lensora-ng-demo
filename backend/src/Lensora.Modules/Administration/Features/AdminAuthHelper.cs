using System.Security.Claims;
using Lensora.Modules.Identity.Domain;
using Microsoft.AspNetCore.Http;

namespace Lensora.Modules.Administration.Features;

internal static class AdminAuthHelper
{
    public static IResult? EnsurePlatformAdmin(HttpContext httpContext, out Guid adminUserId, out string adminEmail)
    {
        adminUserId = Guid.Empty;
        adminEmail = string.Empty;

        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out adminUserId))
        {
            return Results.Unauthorized();
        }

        var roleClaim = httpContext.User.FindFirst(ClaimTypes.Role)?.Value;
        if (!string.Equals(roleClaim, UserRoles.PlatformAdmin, StringComparison.OrdinalIgnoreCase))
        {
            return Results.Forbid();
        }

        adminEmail = httpContext.User.FindFirst(ClaimTypes.Email)?.Value ?? "admin@lensora.com";
        return null;
    }
}
