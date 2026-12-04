using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Subscriptions.Contracts;
using Lensora.Modules.Subscriptions.Domain;
using Lensora.Modules.Subscriptions.Features.GetMySubscription;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Subscriptions.Features.Subscribe;

public static class SubscribeStudioEndpoint
{
    [WolverinePost("/api/subscriptions/subscribe")]
    public static async Task<IResult> Post(
        SubscribeStudioRequest request,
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

        var studio = await GetMyStudioSubscriptionEndpoint.ResolveOwnedStudioAsync(userId, dbContext, cancellationToken);
        if (studio is null)
        {
            return Results.Forbid();
        }

        var normalizedCode = request.PlanCode?.Trim().ToLowerInvariant() ?? string.Empty;
        var plan = await dbContext.Set<SubscriptionPlan>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Code == normalizedCode && p.IsActive, cancellationToken);

        if (plan is null)
        {
            return Results.BadRequest(new { message = $"Subscription plan '{request.PlanCode}' was not found." });
        }

        if (!Enum.TryParse<BillingInterval>(request.BillingInterval, ignoreCase: true, out var interval))
        {
            return Results.BadRequest(new { message = "BillingInterval must be 'Monthly' or 'Annual'." });
        }

        var now = dateTimeProvider.UtcNow;
        var paymentRef = string.IsNullOrWhiteSpace(request.PaymentReference)
            ? $"SUB-{now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8]}"
            : request.PaymentReference.Trim();

        var existing = await dbContext.Set<StudioSubscription>()
            .FirstOrDefaultAsync(s => s.StudioId == studio.Id, cancellationToken);

        if (existing is null)
        {
            existing = StudioSubscription.Create(studio.Id, plan, interval, paymentRef, now);
            dbContext.Set<StudioSubscription>().Add(existing);
        }
        else
        {
            existing.ChangePlan(plan, interval, paymentRef, now);
        }

        var chargeAmount = interval == BillingInterval.Annual ? plan.AnnualPrice : plan.MonthlyPrice;
        var invoice = SubscriptionInvoice.CreatePaid(
            existing.Id,
            studio.Id,
            chargeAmount,
            existing.CurrentPeriodStartUtc,
            existing.CurrentPeriodEndUtc,
            paymentRef,
            now);

        dbContext.Set<SubscriptionInvoice>().Add(invoice);
        await dbContext.SaveChangesAsync(cancellationToken);

        var dto = await GetMyStudioSubscriptionEndpoint.BuildDtoAsync(existing, dbContext, cancellationToken);
        return Results.Ok(dto);
    }
}
