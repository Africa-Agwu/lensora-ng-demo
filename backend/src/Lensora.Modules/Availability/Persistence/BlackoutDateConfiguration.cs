using Lensora.Modules.Availability.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Availability.Persistence;

public class BlackoutDateConfiguration : IEntityTypeConfiguration<BlackoutDate>
{
    public void Configure(EntityTypeBuilder<BlackoutDate> builder)
    {
        builder.ToTable("blackout_dates", "availability");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.StudioId)
            .IsRequired();

        builder.Property(b => b.Date)
            .IsRequired();

        builder.Property(b => b.Reason)
            .HasMaxLength(200);

        builder.HasIndex(b => new { b.StudioId, b.Date })
            .IsUnique();
    }
}
