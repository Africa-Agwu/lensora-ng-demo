using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Availability.Domain;

public class BlackoutDate : Entity<Guid>
{
    private BlackoutDate() : base(Guid.NewGuid())
    {
        Reason = string.Empty;
    }

    public Guid StudioId { get; private set; }
    public DateOnly Date { get; private set; }
    public string Reason { get; private set; }

    public static BlackoutDate Create(Guid studioId, DateOnly date, string reason, Guid? id = null)
    {
        return new BlackoutDate
        {
            Id = id ?? Guid.NewGuid(),
            StudioId = studioId,
            Date = date,
            Reason = reason?.Trim() ?? string.Empty
        };
    }
}
