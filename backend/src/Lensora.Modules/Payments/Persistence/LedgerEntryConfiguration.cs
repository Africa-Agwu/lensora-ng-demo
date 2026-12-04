using Lensora.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Payments.Persistence;

public class LedgerEntryConfiguration : IEntityTypeConfiguration<LedgerEntry>
{
    public void Configure(EntityTypeBuilder<LedgerEntry> builder)
    {
        builder.ToTable("ledger_entries", "payments");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.BookingId)
            .IsRequired();

        builder.Property(l => l.Account)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(l => l.Direction)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.ComplexProperty(l => l.Amount, m =>
        {
            m.Property(p => p.AmountMinorUnits).HasColumnName("AmountMinorUnits");
            m.Property(p => p.Currency).HasColumnName("Currency").HasMaxLength(3);
        });

        builder.Property(l => l.Description)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(l => l.CreatedAtUtc)
            .IsRequired();
    }
}
