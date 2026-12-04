using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Bookings.Features.CreateBooking;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Studios.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Bookings.Features.GetBookingById;

public static class GetBookingByIdEndpoint
{
    [WolverineGet("/api/bookings/{id:guid}")]
    public static async Task<IResult> Get(
        Guid id,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var booking = await dbContext.Set<Booking>()
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

        if (booking is null)
        {
            return Results.NotFound(new { message = $"Booking with ID '{id}' not found." });
        }

        var studio = await dbContext.Set<Studio>().AsNoTracking().FirstOrDefaultAsync(s => s.Id == booking.StudioId, cancellationToken);
        var customer = await dbContext.Set<User>().AsNoTracking().FirstOrDefaultAsync(u => u.Id == booking.CustomerUserId, cancellationToken);

        return Results.Ok(CreateBookingEndpoint.MapToDto(booking, studio, customer));
    }
}
