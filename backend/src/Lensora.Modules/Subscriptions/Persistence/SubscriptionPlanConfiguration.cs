using Lensora.Modules.Subscriptions.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Subscriptions.Persistence;

public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.ToTable("subscription_plans", "subscriptions");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Code).IsRequired().HasMaxLength(50);
        builder.HasIndex(p => p.Code).IsUnique();

        builder.Property(p => p.Name).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Description).IsRequired().HasMaxLength(500);

        builder.ComplexProperty(p => p.MonthlyPrice, money =>
        {
            money.Property(m => m.AmountMinorUnits).HasColumnName("MonthlyPriceMinorUnits").IsRequired();
            money.Property(m => m.Currency).HasColumnName("MonthlyPriceCurrency").HasMaxLength(3).IsRequired();
        });

        builder.ComplexProperty(p => p.AnnualPrice, money =>
        {
            money.Property(m => m.AmountMinorUnits).HasColumnName("AnnualPriceMinorUnits").IsRequired();
            money.Property(m => m.Currency).HasColumnName("AnnualPriceCurrency").HasMaxLength(3).IsRequired();
        });

        builder.Property(p => p.CommissionRatePercent).HasPrecision(5, 2).IsRequired();
        builder.Property(p => p.MaxPackages).IsRequired();
        builder.Property(p => p.MaxTeamMembers).IsRequired();
        builder.Property(p => p.MaxGalleryStorageGb).IsRequired();
        builder.Property(p => p.ExternalBookingsEnabled).IsRequired();
        builder.Property(p => p.AnalyticsEnabled).IsRequired();
        builder.Property(p => p.IsActive).IsRequired();
        builder.Property(p => p.CreatedAtUtc).IsRequired();
    }
}
