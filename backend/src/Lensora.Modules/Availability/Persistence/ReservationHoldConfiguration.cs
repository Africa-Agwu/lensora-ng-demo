using Lensora.Modules.Availability.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Availability.Persistence;

public class ReservationHoldConfiguration : IEntityTypeConfiguration<ReservationHold>
{
    public void Configure(EntityTypeBuilder<ReservationHold> builder)
    {
        builder.ToTable("reservation_holds", "availability");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.StudioId)
            .IsRequired();

        builder.Property(h => h.CustomerUserId)
            .IsRequired();

        builder.Property(h => h.Date)
            .IsRequired();

        builder.Property(h => h.SlotTime)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(h => h.ExpiresAtUtc)
            .IsRequired();

        builder.Property(h => h.IsReleased)
            .IsRequired();

        builder.HasIndex(h => new { h.StudioId, h.Date, h.SlotTime });
    }
}
