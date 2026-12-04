using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Administration.Contracts;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Payments.Domain;
using Lensora.Modules.Studios.Domain;
using Lensora.Modules.Subscriptions.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Administration.Features.Overview;

public static class GetPlatformOverviewEndpoint
{
    [WolverineGet("/api/admin/overview")]
    public static async Task<IResult> Get(
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var authError = AdminAuthHelper.EnsurePlatformAdmin(httpContext, out _, out _);
        if (authError is not null) return authError;

        var totalUsers = await dbContext.Set<User>().CountAsync(cancellationToken);
        var activeUsers = await dbContext.Set<User>().CountAsync(u => u.IsActive, cancellationToken);

        var totalStudios = await dbContext.Set<Studio>().CountAsync(cancellationToken);
        var verifiedStudios = await dbContext.Set<Studio>().CountAsync(s => s.IsVerified, cancellationToken);

        var bookings = await dbContext.Set<Booking>()
            .AsNoTracking()
            .Select(b => new { b.Status, Amount = b.Subtotal.AmountMinorUnits })
            .ToListAsync(cancellationToken);

        var confirmedOrCompleted = bookings.Count(b =>
            b.Status == BookingStatus.Confirmed ||
            b.Status == BookingStatus.InProgress ||
            b.Status == BookingStatus.Completed);

        var grossVolumeMinor = bookings
            .Where(b => b.Status != BookingStatus.Cancelled)
            .Sum(b => b.Amount);

        var commissionMinor = (await dbContext.Set<LedgerEntry>()
            .AsNoTracking()
            .Where(l => l.Account == LedgerAccount.PlatformCommission && l.Direction == LedgerEntryDirection.Credit)
            .Select(l => l.Amount.AmountMinorUnits)
            .ToListAsync(cancellationToken))
            .Sum();

        var activeSubscriptions = await dbContext.Set<StudioSubscription>()
            .CountAsync(s => s.Status == SubscriptionStatus.Active, cancellationToken);

        return Results.Ok(new PlatformOverviewDto(
            totalUsers,
            activeUsers,
            totalStudios,
            verifiedStudios,
            bookings.Count,
            confirmedOrCompleted,
            grossVolumeMinor,
            grossVolumeMinor / 100m,
            commissionMinor,
            commissionMinor / 100m,
            activeSubscriptions,
            "NGN"));
    }
}
