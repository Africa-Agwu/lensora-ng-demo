using Lensora.Modules.Studios.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Studios.Persistence;

public class StudioPortfolioItemConfiguration : IEntityTypeConfiguration<StudioPortfolioItem>
{
    public void Configure(EntityTypeBuilder<StudioPortfolioItem> builder)
    {
        builder.ToTable("studio_portfolio_items", "studios");

        builder.HasKey(p => p.Id);
        builder.HasIndex(p => new { p.StudioId, p.SortOrder, p.CreatedAtUtc });

        builder.Property(p => p.StudioId).IsRequired();
        builder.Property(p => p.Title).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Category).IsRequired().HasMaxLength(100);
        builder.Property(p => p.MediaType).IsRequired().HasMaxLength(20);
        builder.Property(p => p.MediaUrl).IsRequired().HasMaxLength(1000);
        builder.Property(p => p.ThumbnailUrl).IsRequired().HasMaxLength(1000);
        builder.Property(p => p.VideoUrl).HasMaxLength(1000);
        builder.Property(p => p.ClientName).HasMaxLength(150);
        builder.Property(p => p.Year).IsRequired().HasMaxLength(10);
        builder.Property(p => p.Aspect).IsRequired().HasMaxLength(20);
        builder.Property(p => p.SortOrder).IsRequired();
        builder.Property(p => p.CreatedAtUtc).IsRequired();
    }
}
