using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Studios.Contracts;
using Lensora.Modules.Studios.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Studios.Features.UpdateStudio;

public static class UpdateStudioEndpoint
{
    [WolverinePut("/api/studios/{id}")]
    public static async Task<IResult> Put(
        Guid id,
        UpdateStudioRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        var studio = await dbContext.Set<Studio>()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (studio == null)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Not Found",
                detail: $"Studio with ID '{id}' was not found.");
        }

        // Check ownership or manager permissions
        if (studio.OwnerUserId != userId)
        {
            var isManager = await dbContext.Set<StudioMember>()
                .AnyAsync(m => m.StudioId == id && m.UserId == userId && (m.Role == StudioMemberRole.Owner || m.Role == StudioMemberRole.Manager), cancellationToken);

            if (!isManager)
            {
                return Results.Forbid();
            }
        }

        studio.UpdateProfile(
            name: request.Name,
            tagline: request.Tagline ?? string.Empty,
            bio: request.Bio ?? string.Empty,
            category: request.Category,
            city: request.City,
            state: request.State,
            country: request.Country,
            address: request.Address ?? string.Empty,
            contactPhone: request.ContactPhone ?? string.Empty,
            instagramHandle: request.InstagramHandle,
            profileImageUrl: request.ProfileImageUrl,
            coverImageUrl: request.CoverImageUrl
        );

        if (request.AcceptsBookings.HasValue)
        {
            studio.SetAcceptingBookings(request.AcceptsBookings.Value);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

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
