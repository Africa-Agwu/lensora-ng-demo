using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Notifications.Domain;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Notifications.Features.MarkAsRead;

public static class MarkNotificationReadEndpoint
{
    [WolverinePost("/api/notifications/{id:guid}/read")]
    public static async Task<IResult> MarkSingle(
        Guid id,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IDateTimeProvider dateTimeProvider,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        var notification = await dbContext.Set<Notification>()
            .FirstOrDefaultAsync(n => n.Id == id, cancellationToken);

        if (notification is null)
        {
            return Results.NotFound(new { message = "Notification not found." });
        }

        if (notification.RecipientUserId != userId)
        {
            return Results.Forbid();
        }

        notification.MarkAsRead(dateTimeProvider.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Ok(new { notification.Id, notification.IsRead, notification.ReadAtUtc });
    }

    [WolverinePost("/api/notifications/read-all")]
    public static async Task<IResult> MarkAll(
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IDateTimeProvider dateTimeProvider,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        var unread = await dbContext.Set<Notification>()
            .Where(n => n.RecipientUserId == userId && !n.IsRead)
            .ToListAsync(cancellationToken);

        var now = dateTimeProvider.UtcNow;
        foreach (var item in unread)
        {
            item.MarkAsRead(now);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Ok(new { markedCount = unread.Count });
    }
}
