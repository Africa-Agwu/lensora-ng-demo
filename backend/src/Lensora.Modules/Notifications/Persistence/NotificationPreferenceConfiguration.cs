using Lensora.Modules.Notifications.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Notifications.Persistence;

public class NotificationPreferenceConfiguration : IEntityTypeConfiguration<NotificationPreference>
{
    public void Configure(EntityTypeBuilder<NotificationPreference> builder)
    {
        builder.ToTable("notification_preferences", "notifications");

        builder.HasKey(p => p.Id);
        builder.HasIndex(p => p.UserId).IsUnique();

        builder.Property(p => p.UserId).IsRequired();
        builder.Property(p => p.EmailBookings).IsRequired();
        builder.Property(p => p.EmailMessages).IsRequired();
        builder.Property(p => p.EmailMarketing).IsRequired();
        builder.Property(p => p.InAppAll).IsRequired();
        builder.Property(p => p.UpdatedAtUtc).IsRequired();
    }
}
