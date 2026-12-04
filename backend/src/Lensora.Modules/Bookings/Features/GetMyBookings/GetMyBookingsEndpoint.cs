using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Bookings.Contracts;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Bookings.Features.CreateBooking;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Studios.Domain;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Bookings.Features.GetMyBookings;

public static class GetMyBookingsEndpoint
{
    [WolverineGet("/api/bookings/my")]
    public static async Task<IResult> Get(
        LensoraDbContext dbContext,
        IUserContext userContext,
        CancellationToken cancellationToken)
    {
        var currentUserId = userContext.UserId ?? IdentitySeedService.DemoClientId;

        // Find studios owned or managed by this user
        var ownedStudioIds = await dbContext.Set<Studio>()
            .AsNoTracking()
            .Where(s => s.OwnerUserId == currentUserId)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var managedStudioIds = await dbContext.Set<StudioMember>()
            .AsNoTracking()
            .Where(m => m.UserId == currentUserId)
            .Select(m => m.StudioId)
            .ToListAsync(cancellationToken);

        var studioScopeIds = ownedStudioIds.Concat(managedStudioIds).Distinct().ToList();

        // Return bookings where user is customer OR studio owner/team member
        var bookings = await dbContext.Set<Booking>()
            .AsNoTracking()
            .Where(b => b.CustomerUserId == currentUserId || studioScopeIds.Contains(b.StudioId))
            .OrderByDescending(b => b.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var studioIds = bookings.Select(b => b.StudioId).Distinct().ToList();
        var customerIds = bookings.Select(b => b.CustomerUserId).Distinct().ToList();

        var studiosById = await dbContext.Set<Studio>()
            .AsNoTracking()
            .Where(s => studioIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        var customersById = await dbContext.Set<User>()
            .AsNoTracking()
            .Where(u => customerIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var dtos = bookings.Select(b =>
            CreateBookingEndpoint.MapToDto(
                b,
                studiosById.GetValueOrDefault(b.StudioId),
                customersById.GetValueOrDefault(b.CustomerUserId)
            )).ToList();

        return Results.Ok(dtos);
    }
}
