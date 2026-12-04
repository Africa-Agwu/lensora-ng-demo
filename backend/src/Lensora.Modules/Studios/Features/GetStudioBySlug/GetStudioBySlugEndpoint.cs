using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Studios.Contracts;
using Lensora.Modules.Studios.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Studios.Features.GetStudioBySlug;

public static class GetStudioBySlugEndpoint
{
    [WolverineGet("/api/studios/{slug}")]
    public static async Task<IResult> Get(
        string slug,
        LensoraDbContext dbContext,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var cleanSlug = Studio.NormalizeSlug(slug);

        var studio = await dbContext.Set<Studio>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Slug == cleanSlug && s.IsPublished, cancellationToken);

        if (studio is null)
        {
            return Results.NotFound(new { message = $"Studio with slug '{slug}' not found." });
        }

        // Only expose direct contact phone/email/street address to studio owner/staff.
        // Public visitors & unbooked customers use on-platform messaging to protect privacy and prevent disintermediation.
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        bool canSeeDirectContact = false;
        if (Guid.TryParse(userIdClaim, out var viewerId))
        {
            canSeeDirectContact = studio.OwnerUserId == viewerId ||
                await dbContext.Set<StudioMember>()
                    .AsNoTracking()
                    .AnyAsync(m => m.StudioId == studio.Id && m.UserId == viewerId, cancellationToken);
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
            canSeeDirectContact ? studio.Address : null,
            canSeeDirectContact ? studio.ContactPhone : null,
            canSeeDirectContact ? studio.ContactEmail : null,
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
