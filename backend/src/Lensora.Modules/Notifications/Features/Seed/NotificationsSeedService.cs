using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Notifications.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Notifications.Features.Seed;

public static class NotificationsSeedService
{
    public static async Task SeedAsync(LensoraDbContext dbContext, ILogger logger)
    {
        if (await dbContext.Set<Notification>().AnyAsync()) return;

        logger.LogInformation("Seeding default Lensora notifications...");

        dbContext.Set<NotificationPreference>().AddRange(
            NotificationPreference.CreateDefault(IdentitySeedService.DemoClientId),
            NotificationPreference.CreateDefault(IdentitySeedService.DemoCreativeId),
            NotificationPreference.CreateDefault(IdentitySeedService.DemoAdminId));

        dbContext.Set<Notification>().AddRange(
            Notification.Create(
                recipientUserId: IdentitySeedService.DemoClientId,
                category: NotificationCategory.Booking,
                title: "Booking confirmed with Ade Visuals",
                body: "Your 35% deposit was received and your Heritage Wedding Collection shoot date is locked.",
                actionUrl: "/client-dashboard"),
            Notification.Create(
                recipientUserId: IdentitySeedService.DemoClientId,
                category: NotificationCategory.Gallery,
                title: "Proofing gallery delivered",
                body: "Amara & Tunde — Landmark Beach Celebration is ready for review and favorite selection.",
                actionUrl: "/galleries/ade-visuals-heritage-wedding"),
            Notification.Create(
                recipientUserId: IdentitySeedService.DemoCreativeId,
                category: NotificationCategory.Booking,
                title: "New confirmed marketplace booking",
                body: "You have a confirmed wedding coverage booking from Amara Okonkwo.",
                actionUrl: "/creative-dashboard"));

        await dbContext.SaveChangesAsync();
        logger.LogInformation("Notifications seed completed successfully.");
    }
}
