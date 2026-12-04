using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Services.Domain;
using Lensora.Modules.Studios.Features.Seed;
using Lensora.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Services.Features.Seed;

public class ServicesSeedService
{
    public static readonly Guid DemoPackageHeritageWeddingId = Guid.Parse("55555555-5555-5555-5555-555555555551");
    public static readonly Guid DemoPackageEditorialId = Guid.Parse("55555555-5555-5555-5555-555555555552");
    public static readonly Guid DemoPackagePortraitId = Guid.Parse("55555555-5555-5555-5555-555555555553");

    public static async Task SeedAsync(LensoraDbContext dbContext, ILogger logger)
    {
        var existing = await dbContext.Set<ServicePackage>()
            .AnyAsync(p => p.StudioId == StudioSeedService.DemoStudioId);

        if (existing)
        {
            return;
        }

        logger.LogInformation("Seeding default Lensora packages for Ade Visuals...");

        var weddingPackage = ServicePackage.Create(
            StudioSeedService.DemoStudioId,
            "Heritage Wedding Collection",
            "Comprehensive luxury wedding documentation across traditional and white ceremonies.",
            Money.FromMinor(75_000_000, "NGN"), // ₦750,000
            10,
            14,
            new[]
            {
                "Full day coverage (up to 10 hours)",
                "350+ fully retouched high-resolution images",
                "Online private client gallery with high-speed download",
                "Complimentary pre-wedding consultation & moodboard",
                "Preview gallery within 48 hours"
            },
            isPopular: true,
            id: DemoPackageHeritageWeddingId
        );

        weddingPackage.AddAddOn(ServiceAddOn.Create(
            DemoPackageHeritageWeddingId,
            "Drone Aerial Cinematography",
            "Licensed drone pilot capturing stunning 4K overhead footage.",
            Money.FromMinor(15_000_000, "NGN") // ₦150,000
        ));

        weddingPackage.AddAddOn(ServiceAddOn.Create(
            DemoPackageHeritageWeddingId,
            "Rush Turnaround (5 Days)",
            "Guaranteed full gallery delivery within 5 business days.",
            Money.FromMinor(10_000_000, "NGN") // ₦100,000
        ));

        weddingPackage.AddAddOn(ServiceAddOn.Create(
            DemoPackageHeritageWeddingId,
            "Handcrafted Leather Album",
            "30-page Italian leather archival photo book.",
            Money.FromMinor(20_000_000, "NGN") // ₦200,000
        ));

        var editorialPackage = ServicePackage.Create(
            StudioSeedService.DemoStudioId,
            "Editorial & Fashion Lookbook",
            "High-fashion lookbook and campaign aesthetics for brands and models.",
            Money.FromMinor(35_000_000, "NGN"), // ₦350,000
            5,
            7,
            new[]
            {
                "5 hours studio or on-location editorial shoot",
                "35 high-end beauty/editorial retouched images",
                "Color grade suited for publication or campaign",
                "Full commercial usage rights"
            },
            isPopular: false,
            id: DemoPackageEditorialId
        );

        var portraitPackage = ServicePackage.Create(
            StudioSeedService.DemoStudioId,
            "Signature Portrait Session",
            "Bespoke personal and executive portraits tailored to your character.",
            Money.FromMinor(18_000_000, "NGN"), // ₦180,000
            2,
            4,
            new[]
            {
                "2 hours in studio or natural light outdoor",
                "15 signature retouched digital portraits",
                "Up to 3 outfit changes",
                "Private web proofing gallery"
            },
            isPopular: false,
            id: DemoPackagePortraitId
        );

        dbContext.Set<ServicePackage>().AddRange(weddingPackage, editorialPackage, portraitPackage);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Packages seed completed successfully.");
    }
}
