using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Contracts;
using Lensora.Modules.Identity.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Identity.Features.CurrentUser;

public static class GetCurrentUserEndpoint
{
    [WolverineGet("/api/auth/me")]
    public static async Task<IResult> Get(
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Ok(new { isAuthenticated = false, user = (AuthUserDto?)null });
        }

        var user = await dbContext.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null || !user.IsActive)
        {
            return Results.Ok(new { isAuthenticated = false, user = (AuthUserDto?)null });
        }

        var dto = new AuthUserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.FullName,
            user.Role,
            user.PhoneNumber,
            user.AvatarUrl
        );

        return Results.Ok(new { isAuthenticated = true, user = dto });
    }
}
