using Lensora.Modules.Bookings.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Bookings.Persistence;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("bookings", "bookings");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Reference)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(b => b.Reference)
            .IsUnique();

        builder.Property(b => b.CustomerUserId)
            .IsRequired();

        builder.Property(b => b.StudioId)
            .IsRequired();

        builder.Property(b => b.PackageId)
            .IsRequired();

        builder.Property(b => b.PackageName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.ShootDate)
            .IsRequired();

        builder.Property(b => b.ShootTime)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(b => b.LocationAddress)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(b => b.Notes)
            .HasMaxLength(2000);

        builder.Property(b => b.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(b => b.Source)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(BookingSource.Marketplace);

        builder.Property(b => b.ExternalClientName)
            .HasMaxLength(150);

        builder.Property(b => b.ExternalClientEmail)
            .HasMaxLength(200);

        builder.Property(b => b.ExternalClientPhone)
            .HasMaxLength(50);

        builder.ComplexProperty(b => b.PackagePrice, m =>
        {
            m.Property(p => p.AmountMinorUnits).HasColumnName("PackagePriceMinorUnits");
            m.Property(p => p.Currency).HasColumnName("PackagePriceCurrency").HasMaxLength(3);
        });

        builder.ComplexProperty(b => b.AddOnsTotal, m =>
        {
            m.Property(p => p.AmountMinorUnits).HasColumnName("AddOnsTotalMinorUnits");
            m.Property(p => p.Currency).HasColumnName("AddOnsTotalCurrency").HasMaxLength(3);
        });

        builder.ComplexProperty(b => b.Subtotal, m =>
        {
            m.Property(p => p.AmountMinorUnits).HasColumnName("SubtotalMinorUnits");
            m.Property(p => p.Currency).HasColumnName("SubtotalCurrency").HasMaxLength(3);
        });

        builder.ComplexProperty(b => b.CommissionAmount, m =>
        {
            m.Property(p => p.AmountMinorUnits).HasColumnName("CommissionAmountMinorUnits");
            m.Property(p => p.Currency).HasColumnName("CommissionAmountCurrency").HasMaxLength(3);
        });

        builder.ComplexProperty(b => b.StudioEarnings, m =>
        {
            m.Property(p => p.AmountMinorUnits).HasColumnName("StudioEarningsMinorUnits");
            m.Property(p => p.Currency).HasColumnName("StudioEarningsCurrency").HasMaxLength(3);
        });

        builder.ComplexProperty(b => b.DepositRequired, m =>
        {
            m.Property(p => p.AmountMinorUnits).HasColumnName("DepositRequiredMinorUnits");
            m.Property(p => p.Currency).HasColumnName("DepositRequiredCurrency").HasMaxLength(3);
        });

        builder.ComplexProperty(b => b.DepositPaid, m =>
        {
            m.Property(p => p.AmountMinorUnits).HasColumnName("DepositPaidMinorUnits");
            m.Property(p => p.Currency).HasColumnName("DepositPaidCurrency").HasMaxLength(3);
        });

        builder.ComplexProperty(b => b.BalanceRemaining, m =>
        {
            m.Property(p => p.AmountMinorUnits).HasColumnName("BalanceRemainingMinorUnits");
            m.Property(p => p.Currency).HasColumnName("BalanceRemainingCurrency").HasMaxLength(3);
        });

        builder.Property(b => b.CommissionRatePercentage)
            .HasPrecision(5, 2);

        builder.Property(b => b.DepositPercentage)
            .HasPrecision(5, 2);

        builder.Property(b => b.ConcurrencyVersion)
            .IsRequired()
            .IsConcurrencyToken();

        builder.Property(b => b.CreatedAtUtc)
            .IsRequired();

        builder.Property(b => b.CancellationReason)
            .HasMaxLength(500);
    }
}
