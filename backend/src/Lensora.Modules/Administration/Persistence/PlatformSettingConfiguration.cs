using Lensora.Modules.Administration.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Administration.Persistence;

public class PlatformSettingConfiguration : IEntityTypeConfiguration<PlatformSetting>
{
    public void Configure(EntityTypeBuilder<PlatformSetting> builder)
    {
        builder.ToTable("platform_settings", "administration");

        builder.HasKey(s => s.Id);
        builder.HasIndex(s => s.Key).IsUnique();

        builder.Property(s => s.Key).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Value).IsRequired().HasMaxLength(500);
        builder.Property(s => s.Description).IsRequired().HasMaxLength(500);
        builder.Property(s => s.UpdatedByUserId);
        builder.Property(s => s.UpdatedAtUtc).IsRequired();
    }
}
