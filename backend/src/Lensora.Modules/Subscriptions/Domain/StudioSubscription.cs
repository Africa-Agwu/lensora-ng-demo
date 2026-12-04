using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Subscriptions.Domain;

public enum SubscriptionStatus
{
    Active = 1,
    PastDue = 2,
    Cancelled = 3
}

public enum BillingInterval
{
    Monthly = 1,
    Annual = 2
}

public class StudioSubscription : Entity<Guid>
{
    private StudioSubscription() { } // EF Core

    public Guid StudioId { get; private set; }
    public Guid PlanId { get; private set; }
    public string PlanCode { get; private set; } = string.Empty;
    public SubscriptionStatus Status { get; private set; }
    public BillingInterval Interval { get; private set; }
    public DateTime CurrentPeriodStartUtc { get; private set; }
    public DateTime CurrentPeriodEndUtc { get; private set; }
    public bool CancelAtPeriodEnd { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }
    public string? LastPaymentReference { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public static StudioSubscription Create(
        Guid studioId,
        SubscriptionPlan plan,
        BillingInterval interval,
        string? paymentReference,
        DateTime? nowUtc = null,
        Guid? id = null)
    {
        var now = nowUtc ?? DateTime.UtcNow;
        var periodEnd = interval == BillingInterval.Annual ? now.AddYears(1) : now.AddMonths(1);

        return new StudioSubscription
        {
            Id = id ?? Guid.NewGuid(),
            StudioId = studioId,
            PlanId = plan.Id,
            PlanCode = plan.Code,
            Status = SubscriptionStatus.Active,
            Interval = interval,
            CurrentPeriodStartUtc = now,
            CurrentPeriodEndUtc = periodEnd,
            CancelAtPeriodEnd = false,
            LastPaymentReference = paymentReference,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    public void ChangePlan(SubscriptionPlan newPlan, BillingInterval interval, string? paymentReference, DateTime? nowUtc = null)
    {
        var now = nowUtc ?? DateTime.UtcNow;
        PlanId = newPlan.Id;
        PlanCode = newPlan.Code;
        Interval = interval;
        Status = SubscriptionStatus.Active;
        CurrentPeriodStartUtc = now;
        CurrentPeriodEndUtc = interval == BillingInterval.Annual ? now.AddYears(1) : now.AddMonths(1);
        CancelAtPeriodEnd = false;
        CancelledAtUtc = null;
        LastPaymentReference = paymentReference;
        UpdatedAtUtc = now;
    }

    public void Cancel(bool immediate, DateTime? nowUtc = null)
    {
        var now = nowUtc ?? DateTime.UtcNow;
        if (immediate)
        {
            Status = SubscriptionStatus.Cancelled;
            CancelAtPeriodEnd = false;
            CancelledAtUtc = now;
        }
        else
        {
            CancelAtPeriodEnd = true;
            CancelledAtUtc = now;
        }
        UpdatedAtUtc = now;
    }
}
