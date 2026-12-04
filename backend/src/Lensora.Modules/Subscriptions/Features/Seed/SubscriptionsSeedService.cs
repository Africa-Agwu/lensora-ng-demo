using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Studios.Features.Seed;
using Lensora.Modules.Subscriptions.Domain;
using Lensora.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Subscriptions.Features.Seed;

public static class SubscriptionsSeedService
{
    public static readonly Guid StarterPlanId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1");
    public static readonly Guid ProPlanId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2");
    public static readonly Guid EnterprisePlanId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3");

    public static async Task SeedAsync(LensoraDbContext dbContext, ILogger logger)
    {
        if (await dbContext.Set<SubscriptionPlan>().AnyAsync()) return;

        logger.LogInformation("Seeding default Lensora subscription plans...");

        var starter = SubscriptionPlan.Create(
            code: "starter",
            name: "Starter Studio",
            description: "Essential marketplace presence for independent photographers & filmmakers.",
            monthlyPrice: Money.Zero("NGN"),
            annualPrice: Money.Zero("NGN"),
            commissionRatePercent: 12.0m,
            maxPackages: 3,
            maxTeamMembers: 1,
            maxGalleryStorageGb: 10,
            externalBookingsEnabled: false,
            analyticsEnabled: false,
            id: StarterPlanId);

        var pro = SubscriptionPlan.Create(
            code: "pro",
            name: "Pro Studio",
            description: "Reduced commission, external client bookings, and high-resolution proofing galleries.",
            monthlyPrice: Money.FromMajor(25000m, "NGN"),
            annualPrice: Money.FromMajor(240000m, "NGN"),
            commissionRatePercent: 8.0m,
            maxPackages: 15,
            maxTeamMembers: 5,
            maxGalleryStorageGb: 250,
            externalBookingsEnabled: true,
            analyticsEnabled: true,
            id: ProPlanId);

        var enterprise = SubscriptionPlan.Create(
            code: "enterprise",
            name: "Enterprise Studio",
            description: "Multi-photographer agencies with lowest platform fees, team seats, and priority placement.",
            monthlyPrice: Money.FromMajor(75000m, "NGN"),
            annualPrice: Money.FromMajor(720000m, "NGN"),
            commissionRatePercent: 5.0m,
            maxPackages: 100,
            maxTeamMembers: 25,
            maxGalleryStorageGb: 2000,
            externalBookingsEnabled: true,
            analyticsEnabled: true,
            id: EnterprisePlanId);

        dbContext.Set<SubscriptionPlan>().AddRange(starter, pro, enterprise);

        // Seed active Pro Studio subscription for Ade Visuals
        var subscription = StudioSubscription.Create(
            studioId: StudioSeedService.DemoStudioId,
            plan: pro,
            interval: BillingInterval.Monthly,
            paymentReference: "SUB-SEED-ADEVISUALS-001");
        dbContext.Set<StudioSubscription>().Add(subscription);

        var invoice = SubscriptionInvoice.CreatePaid(
            studioSubscriptionId: subscription.Id,
            studioId: StudioSeedService.DemoStudioId,
            amount: pro.MonthlyPrice,
            periodStartUtc: subscription.CurrentPeriodStartUtc,
            periodEndUtc: subscription.CurrentPeriodEndUtc,
            paymentReference: "SUB-SEED-ADEVISUALS-001");
        dbContext.Set<SubscriptionInvoice>().Add(invoice);

        await dbContext.SaveChangesAsync();
        logger.LogInformation("Subscriptions seed completed successfully.");
    }
}
