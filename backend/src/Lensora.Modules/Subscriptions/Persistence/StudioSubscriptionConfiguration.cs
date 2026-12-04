using Lensora.Modules.Subscriptions.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Subscriptions.Persistence;

public class StudioSubscriptionConfiguration : IEntityTypeConfiguration<StudioSubscription>
{
    public void Configure(EntityTypeBuilder<StudioSubscription> builder)
    {
        builder.ToTable("studio_subscriptions", "subscriptions");

        builder.HasKey(s => s.Id);
        builder.HasIndex(s => s.StudioId).IsUnique();

        builder.Property(s => s.StudioId).IsRequired();
        builder.Property(s => s.PlanId).IsRequired();
        builder.Property(s => s.PlanCode).IsRequired().HasMaxLength(50);

        builder.Property(s => s.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
        builder.Property(s => s.Interval).IsRequired().HasConversion<string>().HasMaxLength(20);

        builder.Property(s => s.CurrentPeriodStartUtc).IsRequired();
        builder.Property(s => s.CurrentPeriodEndUtc).IsRequired();
        builder.Property(s => s.CancelAtPeriodEnd).IsRequired();
        builder.Property(s => s.CancelledAtUtc);
        builder.Property(s => s.LastPaymentReference).HasMaxLength(150);
        builder.Property(s => s.CreatedAtUtc).IsRequired();
        builder.Property(s => s.UpdatedAtUtc).IsRequired();
    }
}
