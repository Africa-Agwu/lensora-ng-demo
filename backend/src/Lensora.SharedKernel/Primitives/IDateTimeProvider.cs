namespace Lensora.SharedKernel.Primitives;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
    DateOnly TodayUtc { get; }
    DateOnly TodayInZone(string ianaTimeZoneId);
}

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateOnly TodayUtc => DateOnly.FromDateTime(DateTime.UtcNow);

    public DateOnly TodayInZone(string ianaTimeZoneId)
    {
        try
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById(ianaTimeZoneId);
            var localTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone);
            return DateOnly.FromDateTime(localTime);
        }
        catch (TimeZoneNotFoundException)
        {
            return TodayUtc;
        }
    }
}
