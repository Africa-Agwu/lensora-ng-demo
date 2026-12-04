using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Galleries.Domain;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Studios.Features.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Galleries.Features.Seed;

public class GalleriesSeedService
{
    public static readonly Guid DemoGalleryId = Guid.Parse("88888888-8888-8888-8888-888888888881");
    public static readonly Guid DemoMedia1Id = Guid.Parse("88888888-8888-8888-8888-888888888891");

    public static async Task SeedAsync(LensoraDbContext dbContext, ILogger logger)
    {
        var existing = await dbContext.Set<Gallery>()
            .AnyAsync(g => g.Id == DemoGalleryId);

        if (existing)
        {
            return;
        }

        logger.LogInformation("Seeding default client gallery for Ade Visuals...");

        var gallery = Gallery.Create(
            studioId: StudioSeedService.DemoStudioId,
            title: "Amara & Tunde — Landmark Beach Celebration",
            slug: "amara-tunde-wedding",
            coverImageUrl: "https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1600&q=80",
            customerUserId: IdentitySeedService.DemoClientId,
            shootDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-10)),
            id: DemoGalleryId
        );

        gallery.AddMedia(
            title: "First Dance by the Ocean",
            mediaUrl: "https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1600&q=80",
            thumbnailUrl: "https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=400&q=80",
            aspectRatio: "landscape",
            category: "Ceremony",
            sortOrder: 1,
            isFavorite: true,
            id: DemoMedia1Id
        );

        gallery.AddMedia(
            title: "Golden Hour Portrait",
            mediaUrl: "https://images.unsplash.com/photo-1511285560929-80b456fea0bc?auto=format&fit=crop&w=1600&q=80",
            thumbnailUrl: "https://images.unsplash.com/photo-1511285560929-80b456fea0bc?auto=format&fit=crop&w=400&q=80",
            aspectRatio: "portrait",
            category: "Portraits",
            sortOrder: 2,
            isFavorite: false
        );

        gallery.AddMedia(
            title: "Traditional Attire Detail",
            mediaUrl: "https://images.unsplash.com/photo-1583939003579-730e3918a45a?auto=format&fit=crop&w=1600&q=80",
            thumbnailUrl: "https://images.unsplash.com/photo-1583939003579-730e3918a45a?auto=format&fit=crop&w=400&q=80",
            aspectRatio: "portrait",
            category: "Ceremony",
            sortOrder: 3,
            isFavorite: true
        );

        dbContext.Set<Gallery>().Add(gallery);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Galleries seed completed successfully.");
    }
}
