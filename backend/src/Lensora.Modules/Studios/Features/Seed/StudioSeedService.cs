using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Studios.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Studios.Features.Seed;

public static class StudioSeedService
{
    public static readonly Guid DemoStudioId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public static async Task SeedAsync(LensoraDbContext dbContext, ILogger logger)
    {
        var existingStudios = await dbContext.Set<Studio>().AnyAsync();
        if (existingStudios)
        {
            await SeedPortfolioAsync(dbContext, logger);
            return;
        }

        logger.LogInformation("Seeding default Lensora studios...");

        var studio = Studio.Create(
            ownerUserId: IdentitySeedService.DemoCreativeId,
            name: "Ade Visuals",
            slug: "adevisuals",
            tagline: "Editorial & wedding photography capturing unforgettable African stories.",
            bio: "Over 8 years crafting authentic, emotive visual stories across Lagos, Abuja, and destination events across Africa.",
            category: "Weddings & Portraits",
            city: "Lagos",
            state: "Lagos",
            country: "Nigeria",
            address: "14 Victoria Island Boulevard, Lagos",
            contactPhone: "+234 802 987 6543",
            contactEmail: "creative@lensora.com",
            profileImageUrl: "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&w=400&q=80",
            coverImageUrl: "https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1600&q=80",
            id: DemoStudioId
        );

        studio.Verify();
        studio.UpdateRatingStats(4.95, 38);
        for (int i = 0; i < 84; i++) studio.IncrementCompletedShoots();

        var member = StudioMember.Create(studio.Id, IdentitySeedService.DemoCreativeId, StudioMemberRole.Owner);

        dbContext.Set<Studio>().Add(studio);
        dbContext.Set<StudioMember>().Add(member);
        await dbContext.SaveChangesAsync();

        await SeedPortfolioAsync(dbContext, logger);

        logger.LogInformation("Studio seed completed successfully.");
    }

    private static async Task SeedPortfolioAsync(LensoraDbContext dbContext, ILogger logger)
    {
        if (await dbContext.Set<StudioPortfolioItem>().AnyAsync()) return;

        dbContext.Set<StudioPortfolioItem>().AddRange(
            StudioPortfolioItem.Create(
                DemoStudioId,
                "Ikoyi Garden Wedding — Golden Hour",
                "Weddings",
                "image",
                "https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1400&q=80",
                "https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=800&q=80",
                clientName: "Amara & Tunde",
                year: "2026",
                sortOrder: 0),
            StudioPortfolioItem.Create(
                DemoStudioId,
                "Heritage Traditional Ceremony",
                "Weddings",
                "image",
                "https://images.unsplash.com/photo-1511285560929-80b456fea0bc?auto=format&fit=crop&w=1400&q=80",
                "https://images.unsplash.com/photo-1511285560929-80b456fea0bc?auto=format&fit=crop&w=800&q=80",
                clientName: "Kemi & Chidi",
                year: "2026",
                sortOrder: 1),
            StudioPortfolioItem.Create(
                DemoStudioId,
                "Lagos Editorial Fashion Series",
                "Editorial",
                "image",
                "https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=1200&q=80",
                "https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=800&q=80",
                clientName: "Studio Editorial",
                year: "2026",
                sortOrder: 2),
            StudioPortfolioItem.Create(
                DemoStudioId,
                "Cinematography Wedding Reel",
                "Cinematography",
                "video",
                "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerBlazes.mp4",
                "https://images.unsplash.com/photo-1516035069371-29a1b244cc32?auto=format&fit=crop&w=900&q=80",
                videoUrl: "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerBlazes.mp4",
                clientName: "Ade Visuals Cinema",
                year: "2026",
                sortOrder: 3));

        await dbContext.SaveChangesAsync();
        logger.LogInformation("Seeded default studio portfolio photo & video items.");
    }
}
