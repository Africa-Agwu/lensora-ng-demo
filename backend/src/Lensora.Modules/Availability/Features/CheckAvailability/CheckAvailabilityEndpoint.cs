using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Availability.Contracts;
using Lensora.Modules.Availability.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Availability.Features.CheckAvailability;

public static class CheckAvailabilityEndpoint
{
    [WolverineGet("/api/studios/{studioId:guid}/availability")]
    public static async Task<IResult> Get(
        Guid studioId,
        DateOnly? from,
        DateOnly? to,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var startDate = from ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var endDate = to ?? startDate.AddDays(14);

        if (endDate < startDate || endDate.DayNumber - startDate.DayNumber > 60)
        {
            return Results.BadRequest(new { message = "Date range must be between 1 and 60 days." });
        }

        var schedules = await dbContext.Set<WeeklySchedule>()
            .AsNoTracking()
            .Where(s => s.StudioId == studioId)
            .ToDictionaryAsync(s => s.DayOfWeek, cancellationToken);

        var blackouts = await dbContext.Set<BlackoutDate>()
            .AsNoTracking()
            .Where(b => b.StudioId == studioId && b.Date >= startDate && b.Date <= endDate)
            .ToDictionaryAsync(b => b.Date, b => b.Reason, cancellationToken);

        var activeHolds = await dbContext.Set<ReservationHold>()
            .AsNoTracking()
            .Where(h => h.StudioId == studioId && h.Date >= startDate && h.Date <= endDate && !h.IsReleased && h.ExpiresAtUtc > DateTime.UtcNow)
            .ToListAsync(cancellationToken);

        var days = new List<DayAvailabilityDto>();

        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            if (blackouts.TryGetValue(date, out var blackoutReason))
            {
                days.Add(new DayAvailabilityDto(date, false, Array.Empty<TimeSlotDto>()));
                continue;
            }

            schedules.TryGetValue(date.DayOfWeek, out var schedule);
            bool isOpen = schedule != null && schedule.IsWorkingDay;

            var standardSlots = new[] { "09:00", "11:00", "14:00", "16:00" };
            var slots = standardSlots.Select(time =>
            {
                bool isHeld = activeHolds.Any(h => h.Date == date && h.SlotTime == time);
                return new TimeSlotDto(
                    time,
                    isOpen && !isHeld,
                    !isOpen ? "Closed" : isHeld ? "Reserved / Pending" : null
                );
            }).ToList();

            days.Add(new DayAvailabilityDto(date, isOpen, slots));
        }

        return Results.Ok(new StudioAvailabilityResponse(studioId, days));
    }
}
