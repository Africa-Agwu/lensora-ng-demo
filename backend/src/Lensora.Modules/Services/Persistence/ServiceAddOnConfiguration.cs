using Lensora.Modules.Services.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Services.Persistence;

public class ServiceAddOnConfiguration : IEntityTypeConfiguration<ServiceAddOn>
{
    public void Configure(EntityTypeBuilder<ServiceAddOn> builder)
    {
        builder.ToTable("service_add_ons", "services");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.PackageId)
            .IsRequired();

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Description)
            .HasMaxLength(500);

        builder.ComplexProperty(a => a.Price, money =>
        {
            money.Property(m => m.AmountMinorUnits)
                .HasColumnName("PriceMinorUnits")
                .IsRequired();
            money.Property(m => m.Currency)
                .HasColumnName("PriceCurrency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(a => a.IsActive)
            .IsRequired();
    }
}
