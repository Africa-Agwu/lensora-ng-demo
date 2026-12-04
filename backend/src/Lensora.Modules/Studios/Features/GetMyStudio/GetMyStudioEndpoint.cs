using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Studios.Contracts;
using Lensora.Modules.Studios.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Studios.Features.GetMyStudio;

public static class GetMyStudioEndpoint
{
    [WolverineGet("/api/studios/my")]
    public static async Task<IResult> Get(
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Look for studio where user is owner or member
        var studio = await dbContext.Set<Studio>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.OwnerUserId == userId, cancellationToken);

        if (studio == null)
        {
            var membership = await dbContext.Set<StudioMember>()
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.UserId == userId, cancellationToken);

            if (membership != null)
            {
                studio = await dbContext.Set<Studio>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == membership.StudioId, cancellationToken);
            }
        }

        if (studio == null)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Not Found",
                detail: "No studio associated with current user.");
        }

        var dto = new StudioDto(
            studio.Id,
            studio.OwnerUserId,
            studio.Name,
            studio.Slug,
            studio.Tagline,
            studio.Bio,
            studio.Category,
            studio.City,
            studio.State,
            studio.Country,
            studio.Address,
            studio.ContactPhone,
            studio.ContactEmail,
            studio.InstagramHandle,
            studio.ProfileImageUrl,
            studio.CoverImageUrl,
            studio.IsVerified,
            studio.AcceptsBookings,
            studio.RatingAverage,
            studio.ReviewCount,
            studio.CompletedShootsCount,
            $"/studio/{studio.Slug}"
        );

        return Results.Ok(dto);
    }
}
