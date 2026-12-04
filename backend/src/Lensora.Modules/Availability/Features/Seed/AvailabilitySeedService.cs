using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Availability.Domain;
using Lensora.Modules.Studios.Features.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Availability.Features.Seed;

public class AvailabilitySeedService
{
    public static async Task SeedAsync(LensoraDbContext dbContext, ILogger logger)
    {
        var existing = await dbContext.Set<WeeklySchedule>()
            .AnyAsync(s => s.StudioId == StudioSeedService.DemoStudioId);

        if (existing)
        {
            return;
        }

        logger.LogInformation("Seeding default weekly schedule for Ade Visuals...");

        var schedules = new List<WeeklySchedule>
        {
            WeeklySchedule.Create(StudioSeedService.DemoStudioId, DayOfWeek.Monday, true, "09:00", "18:00"),
            WeeklySchedule.Create(StudioSeedService.DemoStudioId, DayOfWeek.Tuesday, true, "09:00", "18:00"),
            WeeklySchedule.Create(StudioSeedService.DemoStudioId, DayOfWeek.Wednesday, true, "09:00", "18:00"),
            WeeklySchedule.Create(StudioSeedService.DemoStudioId, DayOfWeek.Thursday, true, "09:00", "18:00"),
            WeeklySchedule.Create(StudioSeedService.DemoStudioId, DayOfWeek.Friday, true, "09:00", "19:00"),
            WeeklySchedule.Create(StudioSeedService.DemoStudioId, DayOfWeek.Saturday, true, "10:00", "20:00"),
            WeeklySchedule.Create(StudioSeedService.DemoStudioId, DayOfWeek.Sunday, false, "00:00", "00:00")
        };

        dbContext.Set<WeeklySchedule>().AddRange(schedules);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Weekly schedule seed completed successfully.");
    }
}
