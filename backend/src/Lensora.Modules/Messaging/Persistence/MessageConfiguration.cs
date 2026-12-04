using Lensora.Modules.Messaging.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Messaging.Persistence;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages", "messaging");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.ThreadId)
            .IsRequired();

        builder.Property(m => m.SenderUserId)
            .IsRequired();

        builder.Property(m => m.SenderRole)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.Content)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(m => m.EditedAtUtc);

        builder.Property(m => m.CreatedAtUtc)
            .IsRequired();
    }
}
