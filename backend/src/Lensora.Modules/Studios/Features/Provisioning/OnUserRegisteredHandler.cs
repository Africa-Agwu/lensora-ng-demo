using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Contracts;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Studios.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Studios.Features.Provisioning;

public class OnUserRegisteredHandler
{
    public static async Task Handle(
        UserRegisteredEvent @event,
        LensoraDbContext dbContext,
        ILogger<OnUserRegisteredHandler> logger,
        CancellationToken cancellationToken)
    {
        if (@event.Role != UserRoles.StudioOwner)
        {
            return;
        }

        var existingStudio = await dbContext.Set<Studio>()
            .AnyAsync(s => s.OwnerUserId == @event.UserId, cancellationToken);

        if (existingStudio)
        {
            logger.LogInformation("Studio already exists for user {UserId}", @event.UserId);
            return;
        }

        var studioName = string.IsNullOrWhiteSpace(@event.StudioName)
            ? $"{@event.FirstName}'s Studio"
            : @event.StudioName.Trim();

        var studio = Studio.Create(
            ownerUserId: @event.UserId,
            name: studioName,
            contactEmail: @event.Email,
            profileImageUrl: "https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=400&q=80",
            coverImageUrl: "https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1600&q=80"
        );

        var member = StudioMember.Create(studio.Id, @event.UserId, StudioMemberRole.Owner);

        dbContext.Set<Studio>().Add(studio);
        dbContext.Set<StudioMember>().Add(member);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Provisioned studio {StudioName} ({Slug}) for user {UserId}", studio.Name, studio.Slug, @event.UserId);
    }
}
