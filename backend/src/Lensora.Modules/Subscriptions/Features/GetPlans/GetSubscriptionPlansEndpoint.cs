using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Subscriptions.Contracts;
using Lensora.Modules.Subscriptions.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Subscriptions.Features.GetPlans;

public static class GetSubscriptionPlansEndpoint
{
    [WolverineGet("/api/subscriptions/plans")]
    public static async Task<IResult> Get(
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var plans = await dbContext.Set<SubscriptionPlan>()
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync(cancellationToken);

        var dtos = plans
            .OrderBy(p => p.MonthlyPrice.AmountMinorUnits)
            .Select(p => new SubscriptionPlanDto(
                p.Id,
                p.Code,
                p.Name,
                p.Description,
                p.MonthlyPrice.AmountMinorUnits,
                p.MonthlyPrice.AmountMajor,
                p.AnnualPrice.AmountMinorUnits,
                p.AnnualPrice.AmountMajor,
                p.MonthlyPrice.Currency,
                p.CommissionRatePercent,
                p.MaxPackages,
                p.MaxTeamMembers,
                p.MaxGalleryStorageGb,
                p.ExternalBookingsEnabled,
                p.AnalyticsEnabled))
            .ToList();

        return Results.Ok(dtos);
    }
}
