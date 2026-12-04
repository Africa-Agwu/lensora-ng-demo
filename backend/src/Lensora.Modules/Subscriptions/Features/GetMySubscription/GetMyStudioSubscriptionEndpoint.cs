using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Studios.Domain;
using Lensora.Modules.Subscriptions.Contracts;
using Lensora.Modules.Subscriptions.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Subscriptions.Features.GetMySubscription;

public static class GetMyStudioSubscriptionEndpoint
{
    [WolverineGet("/api/subscriptions/my")]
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

        var studio = await ResolveOwnedStudioAsync(userId, dbContext, cancellationToken);
        if (studio is null)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Studio Not Found",
                detail: "Current user does not own or manage a studio.");
        }

        var subscription = await dbContext.Set<StudioSubscription>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudioId == studio.Id, cancellationToken);

        if (subscription is null)
        {
            var starterPlan = await dbContext.Set<SubscriptionPlan>()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Code == "starter", cancellationToken);

            if (starterPlan is null)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Subscription Plan Missing",
                    detail: "Starter plan has not been configured.");
            }

            subscription = StudioSubscription.Create(studio.Id, starterPlan, BillingInterval.Monthly, "SUB-AUTO-STARTER");
            dbContext.Set<StudioSubscription>().Add(subscription);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var dto = await BuildDtoAsync(subscription, dbContext, cancellationToken);
        return Results.Ok(dto);
    }

    internal static async Task<Studio?> ResolveOwnedStudioAsync(
        Guid userId,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var studio = await dbContext.Set<Studio>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.OwnerUserId == userId, cancellationToken);

        if (studio is not null) return studio;

        var membership = await dbContext.Set<StudioMember>()
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.UserId == userId &&
                (m.Role == StudioMemberRole.Owner || m.Role == StudioMemberRole.Manager), cancellationToken);

        if (membership is null) return null;

        return await dbContext.Set<Studio>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == membership.StudioId, cancellationToken);
    }

    internal static async Task<StudioSubscriptionDto> BuildDtoAsync(
        StudioSubscription sub,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var plan = await dbContext.Set<SubscriptionPlan>()
            .AsNoTracking()
            .FirstAsync(p => p.Id == sub.PlanId, cancellationToken);

        var invoices = await dbContext.Set<SubscriptionInvoice>()
            .AsNoTracking()
            .Where(i => i.StudioId == sub.StudioId)
            .OrderByDescending(i => i.CreatedAtUtc)
            .Take(12)
            .ToListAsync(cancellationToken);

        return new StudioSubscriptionDto(
            sub.Id,
            sub.StudioId,
            sub.PlanCode,
            plan.Name,
            sub.Status.ToString(),
            sub.Interval.ToString(),
            sub.CurrentPeriodStartUtc,
            sub.CurrentPeriodEndUtc,
            sub.CancelAtPeriodEnd,
            plan.CommissionRatePercent,
            plan.MaxPackages,
            plan.MaxTeamMembers,
            plan.MaxGalleryStorageGb,
            plan.ExternalBookingsEnabled,
            plan.AnalyticsEnabled,
            invoices.Select(i => new SubscriptionInvoiceDto(
                i.Id,
                i.InvoiceNumber,
                i.Amount.AmountMinorUnits,
                i.Amount.AmountMajor,
                i.Amount.Currency,
                i.Status.ToString(),
                i.PeriodStartUtc,
                i.PeriodEndUtc,
                i.PaidAtUtc,
                i.PaymentReference)).ToList());
    }
}
