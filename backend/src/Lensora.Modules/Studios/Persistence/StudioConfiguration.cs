using Lensora.Modules.Studios.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Studios.Persistence;

public class StudioConfiguration : IEntityTypeConfiguration<Studio>
{
    public void Configure(EntityTypeBuilder<Studio> builder)
    {
        builder.ToTable("studios", "studios");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.OwnerUserId)
            .IsRequired();

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.Slug)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(s => s.Slug)
            .IsUnique();

        builder.Property(s => s.Tagline)
            .HasMaxLength(300);

        builder.Property(s => s.Bio)
            .HasMaxLength(2000);

        builder.Property(s => s.Category)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.State)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Country)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Address)
            .HasMaxLength(500);

        builder.Property(s => s.ContactPhone)
            .HasMaxLength(30);

        builder.Property(s => s.ContactEmail)
            .HasMaxLength(256);

        builder.Property(s => s.InstagramHandle)
            .HasMaxLength(100);

        builder.Property(s => s.ProfileImageUrl)
            .HasMaxLength(1000);

        builder.Property(s => s.CoverImageUrl)
            .HasMaxLength(1000);

        builder.Property(s => s.CommissionRatePercentage)
            .HasPrecision(5, 2);

        builder.Property(s => s.RatingAverage)
            .HasPrecision(3, 2);

        builder.Property(s => s.CreatedAtUtc)
            .IsRequired();
    }
}
