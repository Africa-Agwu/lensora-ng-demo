namespace Lensora.Modules.Bookings.Domain;

public enum BookingStatus
{
    Draft = 0,
    PendingPayment = 1,
    Confirmed = 2,
    InProgress = 3,
    Delivered = 4,
    Completed = 5,
    Cancelled = 6
}
