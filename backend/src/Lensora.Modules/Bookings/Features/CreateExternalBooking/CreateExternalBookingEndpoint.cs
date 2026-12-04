using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Bookings.Contracts;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Bookings.Features.CreateBooking;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Services.Domain;
using Lensora.Modules.Studios.Domain;
using Lensora.SharedKernel.ValueObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Bookings.Features.CreateExternalBooking;

public static class CreateExternalBookingEndpoint
{
    [WolverinePost("/api/bookings/external")]
    public static async Task<IResult> Post(
        CreateExternalBookingRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(request.ClientName))
        {
            return Results.BadRequest(new { message = "Client name is required for external bookings." });
        }

        if (string.IsNullOrWhiteSpace(request.LocationAddress))
        {
            return Results.BadRequest(new { message = "Shoot location is required." });
        }

        var studio = await dbContext.Set<Studio>()
            .FirstOrDefaultAsync(s => s.OwnerUserId == userId, cancellationToken);

        if (studio is null)
        {
            var membership = await dbContext.Set<StudioMember>()
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.UserId == userId && (m.Role == StudioMemberRole.Owner || m.Role == StudioMemberRole.Manager), cancellationToken);

            if (membership is not null)
            {
                studio = await dbContext.Set<Studio>()
                    .FirstOrDefaultAsync(s => s.Id == membership.StudioId, cancellationToken);
            }
        }

        if (studio is null)
        {
            return Results.Forbid();
        }

        Guid packageId = Guid.Empty;
        string packageName;
        Money totalAmount;

        if (request.PackageId.HasValue && request.PackageId.Value != Guid.Empty)
        {
            var pkg = await dbContext.Set<ServicePackage>()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.PackageId.Value && p.StudioId == studio.Id, cancellationToken);

            if (pkg is null)
            {
                return Results.BadRequest(new { message = "Selected package does not belong to your studio." });
            }

            packageId = pkg.Id;
            packageName = string.IsNullOrWhiteSpace(request.CustomPackageName) ? pkg.Name : request.CustomPackageName.Trim();
            totalAmount = request.CustomPriceMinorUnits.HasValue && request.CustomPriceMinorUnits.Value > 0
                ? Money.FromMinor(request.CustomPriceMinorUnits.Value, request.Currency ?? pkg.Price.Currency)
                : pkg.Price;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.CustomPackageName))
            {
                return Results.BadRequest(new { message = "Provide either a studio package or a custom shoot title." });
            }

            if (!request.CustomPriceMinorUnits.HasValue || request.CustomPriceMinorUnits.Value <= 0)
            {
                return Results.BadRequest(new { message = "Total shoot amount must be greater than zero." });
            }

            packageName = request.CustomPackageName.Trim();
            totalAmount = Money.FromMinor(request.CustomPriceMinorUnits.Value, request.Currency ?? "NGN");
        }

        var depositPaid = Money.FromMinor(Math.Max(0L, request.DepositPaidMinorUnits), totalAmount.Currency);

        var booking = Booking.CreateExternal(
            recordedByOwnerUserId: userId,
            studioId: studio.Id,
            packageId: packageId,
            packageName: packageName,
            totalAmount: totalAmount,
            depositPaid: depositPaid,
            shootDate: request.ShootDate,
            shootTime: request.ShootTime,
            locationAddress: request.LocationAddress,
            clientName: request.ClientName,
            clientEmail: request.ClientEmail,
            clientPhone: request.ClientPhone,
            notes: request.Notes
        );

        var owner = await dbContext.Set<User>().AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        dbContext.Set<Booking>().Add(booking);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Created($"/api/bookings/{booking.Id}", CreateBookingEndpoint.MapToDto(booking, studio, owner));
    }
}
