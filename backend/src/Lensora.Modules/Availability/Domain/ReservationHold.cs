using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Availability.Domain;

public class ReservationHold : AggregateRoot<Guid>
{
    private ReservationHold() : base(Guid.NewGuid())
    {
        SlotTime = "10:00";
    }

    public Guid StudioId { get; private set; }
    public Guid CustomerUserId { get; private set; }
    public DateOnly Date { get; private set; }
    public string SlotTime { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public bool IsReleased { get; private set; }

    public static ReservationHold Create(
        Guid studioId,
        Guid customerUserId,
        DateOnly date,
        string slotTime,
        TimeSpan holdDuration,
        Guid? id = null)
    {
        return new ReservationHold
        {
            Id = id ?? Guid.NewGuid(),
            StudioId = studioId,
            CustomerUserId = customerUserId,
            Date = date,
            SlotTime = slotTime,
            ExpiresAtUtc = DateTime.UtcNow.Add(holdDuration),
            IsReleased = false
        };
    }

    public bool IsActive => !IsReleased && ExpiresAtUtc > DateTime.UtcNow;

    public void Release()
    {
        IsReleased = true;
    }
}
