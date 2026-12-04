using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Services.Features.Seed;
using Lensora.Modules.Studios.Features.Seed;
using Lensora.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Bookings.Features.Seed;

public class BookingSeedService
{
    public static readonly Guid DemoBookingId = Guid.Parse("66666666-6666-6666-6666-666666666661");

    public static async Task SeedAsync(LensoraDbContext dbContext, ILogger logger)
    {
        var existing = await dbContext.Set<Booking>()
            .AnyAsync(b => b.Id == DemoBookingId);

        if (existing)
        {
            return;
        }

        logger.LogInformation("Seeding default demo booking for Ade Visuals...");

        var booking = Booking.Create(
            customerUserId: IdentitySeedService.DemoClientId,
            studioId: StudioSeedService.DemoStudioId,
            packageId: ServicesSeedService.DemoPackageHeritageWeddingId,
            packageName: "Heritage Wedding Collection",
            packagePrice: Money.FromMinor(75_000_000, "NGN"), // ₦750,000
            addOnsTotal: Money.FromMinor(15_000_000, "NGN"), // ₦150,000 Drone Aerial
            shootDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)),
            shootTime: "11:00",
            locationAddress: "Landmark Event Centre, Victoria Island, Lagos",
            notes: "Traditional engagement followed by reception shoot.",
            id: DemoBookingId
        );

        // Confirm 35% deposit payment
        booking.ConfirmPayment(
            depositPaid: booking.DepositRequired,
            paymentReference: "PAY-DEMO-SEED-REF-001"
        );

        dbContext.Set<Booking>().Add(booking);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Booking seed completed successfully.");
    }
}
