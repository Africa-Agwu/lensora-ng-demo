using Lensora.Modules.Studios.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Studios.Persistence;

public class StudioMemberConfiguration : IEntityTypeConfiguration<StudioMember>
{
    public void Configure(EntityTypeBuilder<StudioMember> builder)
    {
        builder.ToTable("studio_members", "studios");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.StudioId)
            .IsRequired();

        builder.Property(m => m.UserId)
            .IsRequired();

        builder.Property(m => m.Role)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(m => new { m.StudioId, m.UserId })
            .IsUnique();

        builder.Property(m => m.JoinedAtUtc)
            .IsRequired();
    }
}
