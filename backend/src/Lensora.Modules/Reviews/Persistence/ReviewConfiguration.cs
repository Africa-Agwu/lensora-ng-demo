using Lensora.Modules.Reviews.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Reviews.Persistence;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("reviews", "reviews");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.StudioId)
            .IsRequired();

        builder.Property(r => r.CustomerUserId)
            .IsRequired();

        builder.Property(r => r.AuthorName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(r => r.AuthorAvatarUrl)
            .HasMaxLength(1000);

        builder.Property(r => r.Rating)
            .IsRequired();

        builder.Property(r => r.Comment)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(r => r.ShootType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.IsVerifiedBooking)
            .IsRequired();

        builder.Property(r => r.CreatedAtUtc)
            .IsRequired();
    }
}
