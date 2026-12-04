using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Reviews.Contracts;
using Lensora.Modules.Reviews.Domain;
using Lensora.Modules.Studios.Domain;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Reviews.Features.CreateReview;

public static class CreateReviewEndpoint
{
    [WolverinePost("/api/reviews")]
    public static async Task<IResult> Post(
        CreateReviewRequest request,
        LensoraDbContext dbContext,
        IUserContext userContext,
        CancellationToken cancellationToken)
    {
        var currentUserId = userContext.UserId ?? IdentitySeedService.DemoClientId;

        var studio = await dbContext.Set<Studio>()
            .FirstOrDefaultAsync(s => s.Id == request.StudioId, cancellationToken);

        if (studio is null)
        {
            return Results.NotFound(new { message = $"Studio with ID '{request.StudioId}' not found." });
        }

        var customer = await dbContext.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUserId, cancellationToken);

        var authorName = customer is not null ? $"{customer.FirstName} {customer.LastName}" : "Verified Client";
        var authorAvatar = customer?.AvatarUrl ?? "https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=200&q=80";

        var review = Review.Create(
            studioId: request.StudioId,
            customerUserId: currentUserId,
            authorName: authorName,
            authorAvatarUrl: authorAvatar,
            rating: request.Rating,
            comment: request.Comment,
            shootType: request.ShootType,
            bookingId: request.BookingId,
            isVerifiedBooking: true
        );

        dbContext.Set<Review>().Add(review);

        // Recalculate studio rating stats
        var allReviews = await dbContext.Set<Review>()
            .Where(r => r.StudioId == request.StudioId)
            .Select(r => r.Rating)
            .ToListAsync(cancellationToken);

        allReviews.Add(review.Rating);
        double newAverage = Math.Round(allReviews.Average(), 2);
        studio.UpdateRatingStats(newAverage, allReviews.Count);

        await dbContext.SaveChangesAsync(cancellationToken);

        var dto = new ReviewDto(
            review.Id,
            review.StudioId,
            review.AuthorName,
            review.AuthorAvatarUrl,
            review.Rating,
            review.Comment,
            review.ShootType,
            review.IsVerifiedBooking,
            review.CreatedAtUtc
        );

        return Results.Created($"/api/reviews/{review.Id}", dto);
    }
}
