using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Reviews.Contracts;
using Lensora.Modules.Reviews.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Reviews.Features.GetStudioReviews;

public static class GetStudioReviewsEndpoint
{
    [WolverineGet("/api/studios/{studioId:guid}/reviews")]
    public static async Task<IResult> Get(
        Guid studioId,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var reviews = await dbContext.Set<Review>()
            .AsNoTracking()
            .Where(r => r.StudioId == studioId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var dtos = reviews.Select(r => new ReviewDto(
            r.Id,
            r.StudioId,
            r.AuthorName,
            r.AuthorAvatarUrl,
            r.Rating,
            r.Comment,
            r.ShootType,
            r.IsVerifiedBooking,
            r.CreatedAtUtc
        )).ToList();

        return Results.Ok(dtos);
    }
}
