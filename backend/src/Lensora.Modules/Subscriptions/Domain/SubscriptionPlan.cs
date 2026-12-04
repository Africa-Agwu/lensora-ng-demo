using Lensora.SharedKernel.Primitives;
using Lensora.SharedKernel.ValueObjects;

namespace Lensora.Modules.Subscriptions.Domain;

public class SubscriptionPlan : Entity<Guid>
{
    private SubscriptionPlan() { } // EF Core

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Money MonthlyPrice { get; private set; }
    public Money AnnualPrice { get; private set; }
    public decimal CommissionRatePercent { get; private set; }
    public int MaxPackages { get; private set; }
    public int MaxTeamMembers { get; private set; }
    public int MaxGalleryStorageGb { get; private set; }
    public bool ExternalBookingsEnabled { get; private set; }
    public bool AnalyticsEnabled { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static SubscriptionPlan Create(
        string code,
        string name,
        string description,
        Money monthlyPrice,
        Money annualPrice,
        decimal commissionRatePercent,
        int maxPackages,
        int maxTeamMembers,
        int maxGalleryStorageGb,
        bool externalBookingsEnabled,
        bool analyticsEnabled,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Plan code is required.", nameof(code));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Plan name is required.", nameof(name));
        if (commissionRatePercent < 0 || commissionRatePercent > 50)
            throw new ArgumentOutOfRangeException(nameof(commissionRatePercent));

        return new SubscriptionPlan
        {
            Id = id ?? Guid.NewGuid(),
            Code = code.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            Description = description.Trim(),
            MonthlyPrice = monthlyPrice,
            AnnualPrice = annualPrice,
            CommissionRatePercent = commissionRatePercent,
            MaxPackages = maxPackages,
            MaxTeamMembers = maxTeamMembers,
            MaxGalleryStorageGb = maxGalleryStorageGb,
            ExternalBookingsEnabled = externalBookingsEnabled,
            AnalyticsEnabled = analyticsEnabled,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
