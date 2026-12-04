namespace Lensora.Modules.Availability.Contracts;

public record TimeSlotDto(
    string Time,
    bool IsAvailable,
    string? ReasonUnavailable = null
);

public record DayAvailabilityDto(
    DateOnly Date,
    bool IsOpen,
    IReadOnlyList<TimeSlotDto> Slots
);

public record StudioAvailabilityResponse(
    Guid StudioId,
    IReadOnlyList<DayAvailabilityDto> Days
);
