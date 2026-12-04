using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Bookings.Contracts;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Bookings.Features.CreateBooking;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Bookings.Features.UpdateBookingStatus;

public static class UpdateBookingStatusEndpoint
{
    [WolverinePatch("/api/bookings/{id:guid}/status")]
    public static async Task<IResult> Patch(
        Guid id,
        UpdateBookingStatusRequest request,
        LensoraDbContext dbContext,
        IUserContext userContext,
        CancellationToken cancellationToken)
    {
        var booking = await dbContext.Set<Booking>()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

        if (booking is null)
        {
            return Results.NotFound(new { message = $"Booking with ID '{id}' not found." });
        }

        if (!Enum.TryParse<BookingStatus>(request.Status, true, out var targetStatus))
        {
            return Results.BadRequest(new { message = $"Invalid booking status '{request.Status}'." });
        }

        if (targetStatus == BookingStatus.Cancelled)
        {
            var userId = userContext.UserId ?? IdentitySeedService.DemoClientId;
            booking.Cancel(request.Reason ?? "Cancelled by user request.", userId);
        }
        else
        {
            booking.TransitionTo(targetStatus);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Ok(CreateBookingEndpoint.MapToDto(booking));
    }
}
