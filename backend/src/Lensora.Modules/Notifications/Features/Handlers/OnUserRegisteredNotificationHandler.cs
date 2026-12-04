using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Contracts;
using Lensora.Modules.Notifications.Domain;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Notifications.Features.Handlers;

public static class OnUserRegisteredNotificationHandler
{
    public static async Task Handle(
        UserRegisteredEvent evt,
        LensoraDbContext dbContext,
        ILogger<Notification> logger,
        CancellationToken cancellationToken)
    {
        var preference = NotificationPreference.CreateDefault(evt.UserId);
        dbContext.Set<NotificationPreference>().Add(preference);

        var isStudio = !string.IsNullOrWhiteSpace(evt.StudioName);
        var title = isStudio ? "Your studio workspace is ready" : "Welcome to Lensora";
        var body = isStudio
            ? $"Welcome {evt.FirstName}! Your studio '{evt.StudioName}' has been created. Publish your packages to accept bookings."
            : $"Welcome {evt.FirstName}! Discover verified photographers and cinematographers for your next shoot.";

        var welcome = Notification.Create(
            recipientUserId: evt.UserId,
            category: NotificationCategory.System,
            title: title,
            body: body,
            actionUrl: isStudio ? "/creative-dashboard" : "/explore");

        dbContext.Set<Notification>().Add(welcome);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Dispatched welcome notification for newly registered user {UserId}", evt.UserId);
    }
}
