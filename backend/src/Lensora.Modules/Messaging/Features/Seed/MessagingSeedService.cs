using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Messaging.Domain;
using Lensora.Modules.Studios.Features.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Messaging.Features.Seed;

public class MessagingSeedService
{
    public static readonly Guid DemoThreadId = Guid.Parse("77777777-7777-7777-7777-777777777771");

    public static async Task SeedAsync(LensoraDbContext dbContext, ILogger logger)
    {
        var existing = await dbContext.Set<MessageThread>()
            .AnyAsync(t => t.Id == DemoThreadId);

        if (existing)
        {
            return;
        }

        logger.LogInformation("Seeding default messaging thread for Ade Visuals...");

        var thread = MessageThread.Create(
            studioId: StudioSeedService.DemoStudioId,
            customerUserId: IdentitySeedService.DemoClientId,
            subject: "Wedding Shoot Moodboard & Schedule",
            bookingId: null,
            id: DemoThreadId
        );

        thread.AddMessage(
            IdentitySeedService.DemoClientId,
            "Customer",
            "Hello Ade! We loved your portfolio and wanted to ask if you have experience with outdoor receptions at Landmark Beach?"
        );

        thread.AddMessage(
            IdentitySeedService.DemoCreativeId,
            "Studio",
            "Hi Amara! Yes, absolutely. We've shot over a dozen receptions at Landmark. Golden hour right by the water produces incredible lighting!"
        );

        dbContext.Set<MessageThread>().Add(thread);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Messaging seed completed successfully.");
    }
}
