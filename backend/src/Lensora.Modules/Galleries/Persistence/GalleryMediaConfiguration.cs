using Lensora.Modules.Galleries.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Galleries.Persistence;

public class GalleryMediaConfiguration : IEntityTypeConfiguration<GalleryMedia>
{
    public void Configure(EntityTypeBuilder<GalleryMedia> builder)
    {
        builder.ToTable("gallery_media", "galleries");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.GalleryId)
            .IsRequired();

        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.MediaUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(m => m.ThumbnailUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(m => m.AspectRatio)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(m => m.Category)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.IsFavorite)
            .IsRequired();

        builder.Property(m => m.CreatedAtUtc)
            .IsRequired();
    }
}
