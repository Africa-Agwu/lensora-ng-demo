using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Payments.Contracts;
using Lensora.Modules.Payments.Domain;
using Lensora.Modules.Studios.Domain;
using Lensora.Modules.Subscriptions.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Payments.Features.GetStudioEarnings;

public static class GetStudioEarningsEndpoint
{
    [WolverineGet("/api/payments/studio-earnings")]
    public static async Task<IResult> Get(
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        var studio = await dbContext.Set<Studio>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.OwnerUserId == userId, cancellationToken);

        if (studio is null)
        {
            var membership = await dbContext.Set<StudioMember>()
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.UserId == userId && (m.Role == StudioMemberRole.Owner || m.Role == StudioMemberRole.Manager), cancellationToken);

            if (membership is not null)
            {
                studio = await dbContext.Set<Studio>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == membership.StudioId, cancellationToken);
            }
        }

        if (studio is null)
        {
            return Results.Forbid();
        }

        var bookings = await dbContext.Set<Booking>()
            .AsNoTracking()
            .Where(b => b.StudioId == studio.Id)
            .OrderByDescending(b => b.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var activePipelineBookings = bookings
            .Where(b => b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.PendingPayment && b.Status != BookingStatus.Draft)
            .ToList();

        long totalGrossMinor = activePipelineBookings.Sum(b => b.Subtotal.AmountMinorUnits);
        long netStudioEarningsMinor = activePipelineBookings.Sum(b => b.StudioEarnings.AmountMinorUnits);
        long commissionMinor = activePipelineBookings.Sum(b => b.CommissionAmount.AmountMinorUnits);
        long collectedMinor = activePipelineBookings.Sum(b => b.DepositPaid.AmountMinorUnits);
        long pendingBalancesMinor = activePipelineBookings.Sum(b => b.BalanceRemaining.AmountMinorUnits);

        int awaitingDepositCount = bookings.Count(b => b.Status == BookingStatus.PendingPayment || b.Status == BookingStatus.Draft);
        int activeCount = bookings.Count(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.InProgress || b.Status == BookingStatus.Delivered);
        int completedCount = bookings.Count(b => b.Status == BookingStatus.Completed);

        var attribution = Enum.GetValues<BookingSource>()
            .Select(source =>
            {
                var sourceBookings = activePipelineBookings.Where(b => b.Source == source).ToList();
                long gross = sourceBookings.Sum(b => b.Subtotal.AmountMinorUnits);
                long net = sourceBookings.Sum(b => b.StudioEarnings.AmountMinorUnits);
                return new BookingSourceBreakdownDto(
                    source.ToString(),
                    sourceBookings.Count,
                    gross,
                    gross / 100m,
                    net,
                    net / 100m
                );
            })
            .ToList();

        var bookingIds = bookings.Select(b => b.Id).ToList();
        var transactions = await dbContext.Set<PaymentTransaction>()
            .AsNoTracking()
            .Where(t => bookingIds.Contains(t.BookingId))
            .OrderByDescending(t => t.CreatedAtUtc)
            .Take(50)
            .ToListAsync(cancellationToken);

        var customerIds = bookings.Select(b => b.CustomerUserId).Distinct().ToList();
        var customersById = await dbContext.Set<User>()
            .AsNoTracking()
            .Where(u => customerIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var bookingsById = bookings.ToDictionary(b => b.Id);

        var txDtos = transactions
            .Where(t => bookingsById.ContainsKey(t.BookingId))
            .Select(t =>
            {
                var b = bookingsById[t.BookingId];
                var clientName = !string.IsNullOrWhiteSpace(b.ExternalClientName)
                    ? b.ExternalClientName!
                    : customersById.TryGetValue(b.CustomerUserId, out var c)
                        ? $"{c.FirstName} {c.LastName}".Trim()
                        : "Client";
                return new StudioTransactionDto(
                    t.Id,
                    b.Id,
                    b.Reference,
                    b.PackageName,
                    clientName,
                    t.Reference,
                    t.Purpose.ToString(),
                    t.Status.ToString(),
                    t.Amount.AmountMinorUnits,
                    t.Amount.AmountMajor,
                    t.Amount.Currency,
                    t.CreatedAtUtc,
                    t.PaidAtUtc
                );
            })
            .ToList();

        var activeSubscription = await dbContext.Set<StudioSubscription>()
            .AsNoTracking()
            .Where(s => s.StudioId == studio.Id && s.Status == SubscriptionStatus.Active)
            .OrderByDescending(s => s.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        SubscriptionPlan? activePlan = null;
        if (activeSubscription is not null)
        {
            activePlan = await dbContext.Set<SubscriptionPlan>()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == activeSubscription.PlanId, cancellationToken);
        }

        string planCode = activePlan?.Code ?? "starter";
        string planName = activePlan?.Name ?? "Starter Studio";
        decimal commissionRate = activePlan?.CommissionRatePercent ?? studio.CommissionRatePercentage;

        return Results.Ok(new StudioEarningsSummaryDto(
            studio.Id,
            studio.Name,
            "NGN",
            planCode,
            planName,
            commissionRate,
            totalGrossMinor,
            totalGrossMinor / 100m,
            netStudioEarningsMinor,
            netStudioEarningsMinor / 100m,
            commissionMinor,
            commissionMinor / 100m,
            collectedMinor,
            collectedMinor / 100m,
            pendingBalancesMinor,
            pendingBalancesMinor / 100m,
            awaitingDepositCount,
            activeCount,
            completedCount,
            attribution,
            txDtos
        ));
    }
}
