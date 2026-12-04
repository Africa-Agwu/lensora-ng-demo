using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Availability.Domain;

public class WeeklySchedule : Entity<Guid>
{
    private WeeklySchedule() : base(Guid.NewGuid())
    {
        StartTime = "09:00";
        EndTime = "18:00";
        IsWorkingDay = true;
    }

    public Guid StudioId { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public bool IsWorkingDay { get; private set; }
    public string StartTime { get; private set; }
    public string EndTime { get; private set; }

    public static WeeklySchedule Create(
        Guid studioId,
        DayOfWeek dayOfWeek,
        bool isWorkingDay,
        string startTime = "09:00",
        string endTime = "18:00",
        Guid? id = null)
    {
        return new WeeklySchedule
        {
            Id = id ?? Guid.NewGuid(),
            StudioId = studioId,
            DayOfWeek = dayOfWeek,
            IsWorkingDay = isWorkingDay,
            StartTime = startTime,
            EndTime = endTime
        };
    }

    public void Update(bool isWorkingDay, string startTime, string endTime)
    {
        IsWorkingDay = isWorkingDay;
        StartTime = startTime;
        EndTime = endTime;
    }
}
