using Lensora.Modules.Galleries.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Galleries.Persistence;

public class GalleryConfiguration : IEntityTypeConfiguration<Gallery>
{
    public void Configure(EntityTypeBuilder<Gallery> builder)
    {
        builder.ToTable("galleries", "galleries");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.StudioId)
            .IsRequired();

        builder.Property(g => g.BookingId);
        builder.HasIndex(g => g.BookingId);
        builder.HasIndex(g => g.CustomerUserId);

        builder.Property(g => g.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(g => g.Slug)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(g => g.Slug)
            .IsUnique();

        builder.Property(g => g.CoverImageUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(g => g.IsPublished)
            .IsRequired();

        builder.Property(g => g.CreatedAtUtc)
            .IsRequired();

        builder.HasMany(g => g.Media)
            .WithOne()
            .HasForeignKey(m => m.GalleryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
