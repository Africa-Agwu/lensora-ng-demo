using Lensora.Modules.Availability.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lensora.Modules.Availability.Persistence;

public class WeeklyScheduleConfiguration : IEntityTypeConfiguration<WeeklySchedule>
{
    public void Configure(EntityTypeBuilder<WeeklySchedule> builder)
    {
        builder.ToTable("weekly_schedules", "availability");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.StudioId)
            .IsRequired();

        builder.Property(s => s.DayOfWeek)
            .IsRequired();

        builder.Property(s => s.IsWorkingDay)
            .IsRequired();

        builder.Property(s => s.StartTime)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(s => s.EndTime)
            .IsRequired()
            .HasMaxLength(10);

        builder.HasIndex(s => new { s.StudioId, s.DayOfWeek })
            .IsUnique();
    }
}
