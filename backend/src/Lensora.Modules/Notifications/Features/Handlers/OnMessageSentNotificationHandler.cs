using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Notifications.Contracts;
using Lensora.Modules.Notifications.Domain;
using Lensora.SharedKernel.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Notifications.Features.Handlers;

public static class OnMessageSentNotificationHandler
{
    public static async Task Handle(
        MessageSentEvent evt,
        LensoraDbContext dbContext,
        IRealtimeDispatcher realtime,
        ILogger<Notification> logger,
        CancellationToken cancellationToken)
    {
        if (evt.RecipientUserId == Guid.Empty || evt.RecipientUserId == evt.SenderUserId)
        {
            return;
        }

        var snippet = evt.Preview.Length > 120
            ? evt.Preview[..117] + "..."
            : evt.Preview;

        var notification = Notification.Create(
            recipientUserId: evt.RecipientUserId,
            category: NotificationCategory.Message,
            title: $"New message from {evt.SenderName}",
            body: snippet,
            actionUrl: "/messages",
            referenceId: evt.ThreadId);

        dbContext.Set<Notification>().Add(notification);
        await dbContext.SaveChangesAsync(cancellationToken);

        var unreadCount = await dbContext.Set<Notification>()
            .AsNoTracking()
            .CountAsync(n => n.RecipientUserId == evt.RecipientUserId && !n.IsRead, cancellationToken);

        var dto = new NotificationDto(
            notification.Id,
            notification.Category.ToString(),
            notification.Channel.ToString(),
            notification.Title,
            notification.Body,
            notification.ActionUrl,
            notification.ReferenceId,
            notification.IsRead,
            notification.ReadAtUtc,
            notification.CreatedAtUtc
        );

        await realtime.SendNotificationToUserAsync(
            evt.RecipientUserId,
            new { notification = dto, unreadCount },
            cancellationToken);

        logger.LogInformation(
            "Dispatched message notification for recipient {RecipientId} in thread {ThreadId}",
            evt.RecipientUserId,
            evt.ThreadId);
    }
}
