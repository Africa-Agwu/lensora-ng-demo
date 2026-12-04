using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Notifications.Contracts;
using Lensora.Modules.Notifications.Domain;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Notifications.Features.Preferences;

public static class NotificationPreferencesEndpoints
{
    [WolverineGet("/api/notifications/preferences")]
    public static async Task<IResult> Get(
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

        var pref = await dbContext.Set<NotificationPreference>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (pref is null)
        {
            pref = NotificationPreference.CreateDefault(userId, dateTimeProvider.UtcNow);
            dbContext.Set<NotificationPreference>().Add(pref);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return Results.Ok(new NotificationPreferenceDto(
            pref.EmailBookings,
            pref.EmailMessages,
            pref.EmailMarketing,
            pref.InAppAll,
            pref.UpdatedAtUtc));
    }

    [WolverinePut("/api/notifications/preferences")]
    public static async Task<IResult> Put(
        UpdateNotificationPreferencesRequest request,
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

        var now = dateTimeProvider.UtcNow;
        var pref = await dbContext.Set<NotificationPreference>()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (pref is null)
        {
            pref = NotificationPreference.CreateDefault(userId, now);
            pref.Update(request.EmailBookings, request.EmailMessages, request.EmailMarketing, request.InAppAll, now);
            dbContext.Set<NotificationPreference>().Add(pref);
        }
        else
        {
            pref.Update(request.EmailBookings, request.EmailMessages, request.EmailMarketing, request.InAppAll, now);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Ok(new NotificationPreferenceDto(
            pref.EmailBookings,
            pref.EmailMessages,
            pref.EmailMarketing,
            pref.InAppAll,
            pref.UpdatedAtUtc));
    }
}
