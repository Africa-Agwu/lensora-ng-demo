using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Availability.Domain;
using Lensora.Modules.Studios.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Availability.Features.ManageAvailability;

public record StudioScheduleDto(List<int> WorkingDays, List<string> BlackoutDates);

public record UpdateStudioScheduleRequest(List<int> WorkingDays, List<string>? BlackoutDates = null);

public static class ManageAvailabilityEndpoints
{
    [WolverineGet("/api/studios/{studioId:guid}/availability/schedule")]
    public static async Task<IResult> GetSchedule(
        Guid studioId,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var workingDays = await dbContext.Set<WeeklySchedule>()
            .AsNoTracking()
            .Where(w => w.StudioId == studioId && w.IsWorkingDay)
            .Select(w => (int)w.DayOfWeek)
            .ToListAsync(cancellationToken);

        if (workingDays.Count == 0)
        {
            workingDays = [1, 2, 3, 4, 5, 6];
        }

        var blackouts = await dbContext.Set<BlackoutDate>()
            .AsNoTracking()
            .Where(b => b.StudioId == studioId)
            .OrderBy(b => b.Date)
            .Select(b => b.Date.ToString("yyyy-MM-dd"))
            .ToListAsync(cancellationToken);

        return Results.Ok(new StudioScheduleDto(workingDays, blackouts));
    }

    [WolverinePut("/api/studios/{studioId:guid}/availability/schedule")]
    public static async Task<IResult> UpdateSchedule(
        Guid studioId,
        UpdateStudioScheduleRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        var studio = await dbContext.Set<Studio>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == studioId, cancellationToken);

        if (studio is null)
        {
            return Results.NotFound(new { message = "Studio not found." });
        }

        if (studio.OwnerUserId != userId)
        {
            var isManager = await dbContext.Set<StudioMember>()
                .AsNoTracking()
                .AnyAsync(m => m.StudioId == studioId && m.UserId == userId &&
                    (m.Role == StudioMemberRole.Owner || m.Role == StudioMemberRole.Manager), cancellationToken);

            if (!isManager) return Results.Forbid();
        }

        var workingSet = new HashSet<DayOfWeek>(
            (request.WorkingDays ?? new List<int>())
                .Where(d => d >= 0 && d <= 6)
                .Select(d => (DayOfWeek)d));

        var existingSchedules = await dbContext.Set<WeeklySchedule>()
            .Where(w => w.StudioId == studioId)
            .ToListAsync(cancellationToken);

        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            var isWorking = workingSet.Contains(day);
            var existing = existingSchedules.FirstOrDefault(w => w.DayOfWeek == day);
            if (existing is not null)
            {
                existing.Update(isWorking, existing.StartTime, existing.EndTime);
            }
            else
            {
                dbContext.Set<WeeklySchedule>().Add(WeeklySchedule.Create(studioId, day, isWorking));
            }
        }

        if (request.BlackoutDates is not null)
        {
            var existingBlackouts = await dbContext.Set<BlackoutDate>()
                .Where(b => b.StudioId == studioId)
                .ToListAsync(cancellationToken);
            dbContext.Set<BlackoutDate>().RemoveRange(existingBlackouts);

            foreach (var raw in request.BlackoutDates.Distinct())
            {
                if (DateOnly.TryParse(raw, out var parsedDate))
                {
                    dbContext.Set<BlackoutDate>().Add(BlackoutDate.Create(studioId, parsedDate, "Studio blackout"));
                }
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Ok(new StudioScheduleDto(
            workingSet.Select(d => (int)d).OrderBy(d => d).ToList(),
            request.BlackoutDates?.Distinct().OrderBy(d => d).ToList() ?? new List<string>()));
    }
}
