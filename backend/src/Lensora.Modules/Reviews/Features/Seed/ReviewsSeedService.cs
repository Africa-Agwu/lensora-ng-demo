using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Reviews.Domain;
using Lensora.Modules.Studios.Features.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Reviews.Features.Seed;

public class ReviewsSeedService
{
    public static readonly Guid DemoReview1Id = Guid.Parse("99999999-9999-9999-9999-999999999991");
    public static readonly Guid DemoReview2Id = Guid.Parse("99999999-9999-9999-9999-999999999992");

    public static async Task SeedAsync(LensoraDbContext dbContext, ILogger logger)
    {
        var existing = await dbContext.Set<Review>()
            .AnyAsync(r => r.StudioId == StudioSeedService.DemoStudioId);

        if (existing)
        {
            return;
        }

        logger.LogInformation("Seeding default reviews for Ade Visuals...");

        var review1 = Review.Create(
            studioId: StudioSeedService.DemoStudioId,
            customerUserId: IdentitySeedService.DemoClientId,
            authorName: "Amara Nwosu",
            authorAvatarUrl: "https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=200&q=80",
            rating: 5,
            comment: "Ade photographed our traditional wedding in Victoria Island and exceeded all our expectations. Every emotion, fabric detail, and dance sequence was documented with cinematic grace.",
            shootType: "Weddings",
            id: DemoReview1Id
        );

        var review2 = Review.Create(
            studioId: StudioSeedService.DemoStudioId,
            customerUserId: IdentitySeedService.DemoClientId,
            authorName: "Tunde Balogun",
            authorAvatarUrl: "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&w=200&q=80",
            rating: 5,
            comment: "Incredible eye for lighting and color. The turnaround time was faster than promised, and the client gallery made sharing with our families overseas effortless.",
            shootType: "Editorial & Portraits",
            id: DemoReview2Id
        );

        dbContext.Set<Review>().AddRange(review1, review2);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Reviews seed completed successfully.");
    }
}
