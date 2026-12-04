using Lensora.Modules.Administration.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Administration.Persistence;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_logs", "administration");

        builder.HasKey(a => a.Id);
        builder.HasIndex(a => a.CreatedAtUtc);

        builder.Property(a => a.ActorUserId).IsRequired();
        builder.Property(a => a.ActorEmail).IsRequired().HasMaxLength(256);
        builder.Property(a => a.Action).IsRequired().HasMaxLength(100);
        builder.Property(a => a.TargetEntityType).IsRequired().HasMaxLength(100);
        builder.Property(a => a.TargetEntityId).IsRequired().HasMaxLength(100);
        builder.Property(a => a.DetailsJson).IsRequired().HasMaxLength(4000);
        builder.Property(a => a.CreatedAtUtc).IsRequired();
    }
}
