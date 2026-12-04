using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Notifications.Contracts;
using Lensora.Modules.Notifications.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Notifications.Features.GetNotifications;

public static class GetNotificationsEndpoint
{
    [WolverineGet("/api/notifications")]
    public static async Task<IResult> Get(
        HttpContext httpContext,
        LensoraDbContext dbContext,
        bool unreadOnly = false,
        int limit = 25,
        CancellationToken cancellationToken = default)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        var clampedLimit = Math.Clamp(limit, 1, 100);

        var baseQuery = dbContext.Set<Notification>()
            .AsNoTracking()
            .Where(n => n.RecipientUserId == userId);

        var unreadCount = await baseQuery.CountAsync(n => !n.IsRead, cancellationToken);
        var totalCount = await baseQuery.CountAsync(cancellationToken);

        var filtered = unreadOnly ? baseQuery.Where(n => !n.IsRead) : baseQuery;
        var items = await filtered
            .OrderByDescending(n => n.CreatedAtUtc)
            .Take(clampedLimit)
            .Select(n => new NotificationDto(
                n.Id,
                n.Category.ToString(),
                n.Channel.ToString(),
                n.Title,
                n.Body,
                n.ActionUrl,
                n.ReferenceId,
                n.IsRead,
                n.ReadAtUtc,
                n.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Results.Ok(new NotificationsListResponse(unreadCount, totalCount, items));
    }
}
