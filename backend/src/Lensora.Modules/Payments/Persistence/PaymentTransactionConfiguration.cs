using Lensora.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Payments.Persistence;

public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
{
    public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.ToTable("payment_transactions", "payments");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.BookingId)
            .IsRequired();

        builder.Property(t => t.Reference)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(t => t.Reference)
            .IsUnique();

        builder.ComplexProperty(t => t.Amount, m =>
        {
            m.Property(p => p.AmountMinorUnits).HasColumnName("AmountMinorUnits");
            m.Property(p => p.Currency).HasColumnName("Currency").HasMaxLength(3);
        });

        builder.Property(t => t.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(t => t.Gateway)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(t => t.Purpose)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(PaymentPurpose.Deposit);

        builder.Property(t => t.GatewayTransactionId)
            .HasMaxLength(100);

        builder.Property(t => t.CreatedAtUtc)
            .IsRequired();
    }
}
