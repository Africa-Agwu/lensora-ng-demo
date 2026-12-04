using Lensora.Modules.Services.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Services.Persistence;

public class ServicePackageConfiguration : IEntityTypeConfiguration<ServicePackage>
{
    public void Configure(EntityTypeBuilder<ServicePackage> builder)
    {
        builder.ToTable("service_packages", "services");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.StudioId)
            .IsRequired();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Tagline)
            .HasMaxLength(300);

        builder.ComplexProperty(p => p.Price, money =>
        {
            money.Property(m => m.AmountMinorUnits)
                .HasColumnName("PriceMinorUnits")
                .IsRequired();
            money.Property(m => m.Currency)
                .HasColumnName("PriceCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(p => p.DurationHours)
            .IsRequired();

        builder.Property(p => p.TurnaroundDays)
            .IsRequired();

        builder.Property(p => p.DeliverablesJson)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(p => p.IsPopular)
            .IsRequired();

        builder.Property(p => p.IsActive)
            .IsRequired();

        builder.Property(p => p.CreatedAtUtc)
            .IsRequired();

        builder.HasMany(p => p.AddOns)
            .WithOne()
            .HasForeignKey(a => a.PackageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
