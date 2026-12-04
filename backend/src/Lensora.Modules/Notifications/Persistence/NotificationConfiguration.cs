using Lensora.Modules.Notifications.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Notifications.Persistence;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notifications", "notifications");

        builder.HasKey(n => n.Id);
        builder.HasIndex(n => new { n.RecipientUserId, n.IsRead, n.CreatedAtUtc });

        builder.Property(n => n.RecipientUserId).IsRequired();
        builder.Property(n => n.Channel).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(n => n.Category).IsRequired().HasConversion<string>().HasMaxLength(30);
        builder.Property(n => n.Title).IsRequired().HasMaxLength(200);
        builder.Property(n => n.Body).IsRequired().HasMaxLength(1000);
        builder.Property(n => n.ActionUrl).HasMaxLength(300);
        builder.Property(n => n.ReferenceId);
        builder.Property(n => n.IsRead).IsRequired();
        builder.Property(n => n.ReadAtUtc);
        builder.Property(n => n.CreatedAtUtc).IsRequired();
    }
}
