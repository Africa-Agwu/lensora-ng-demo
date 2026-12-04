using Lensora.Modules.Subscriptions.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Subscriptions.Persistence;

public class SubscriptionInvoiceConfiguration : IEntityTypeConfiguration<SubscriptionInvoice>
{
    public void Configure(EntityTypeBuilder<SubscriptionInvoice> builder)
    {
        builder.ToTable("subscription_invoices", "subscriptions");

        builder.HasKey(i => i.Id);
        builder.HasIndex(i => i.InvoiceNumber).IsUnique();

        builder.Property(i => i.StudioSubscriptionId).IsRequired();
        builder.Property(i => i.StudioId).IsRequired();
        builder.Property(i => i.InvoiceNumber).IsRequired().HasMaxLength(60);

        builder.ComplexProperty(i => i.Amount, money =>
        {
            money.Property(m => m.AmountMinorUnits).HasColumnName("AmountMinorUnits").IsRequired();
            money.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3).IsRequired();
        });

        builder.Property(i => i.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(i => i.PeriodStartUtc).IsRequired();
        builder.Property(i => i.PeriodEndUtc).IsRequired();
        builder.Property(i => i.PaidAtUtc);
        builder.Property(i => i.PaymentReference).HasMaxLength(150);
        builder.Property(i => i.CreatedAtUtc).IsRequired();
    }
}
