using System.Text.Json;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Bookings.Contracts;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Services.Domain;
using Lensora.Modules.Studios.Domain;
using Lensora.SharedKernel.Contracts;
using Lensora.SharedKernel.Primitives;
using Lensora.SharedKernel.ValueObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wolverine.Http;

namespace Lensora.Modules.Bookings.Features.CreateBooking;

public static class CreateBookingEndpoint
{
    [WolverinePost("/api/bookings")]
    public static async Task<IResult> Post(
        JsonElement body,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IUserContext userContext,
        CancellationToken cancellationToken)
    {
        // 1. Check if this is a demo state booking from the frontend (which sends "creativeId")
        if (body.TryGetProperty("creativeId", out _))
        {
            var demoService = httpContext.RequestServices.GetService<IDemoStateService>();
            if (demoService != null)
            {
                var existingToken = httpContext.Request.Cookies["lensora_session"];
                var token = demoService.GetOrCreateToken(existingToken, out var isNew);
                if (isNew || string.IsNullOrWhiteSpace(existingToken))
                {
                    httpContext.Response.Cookies.Append("lensora_session", token, new CookieOptions
                    {
                        HttpOnly = true,
                        SameSite = SameSiteMode.Lax,
                        Path = "/",
                        MaxAge = TimeSpan.FromDays(7)
                    });
                }
                var (success, result, error, statusCode) = demoService.CreateBooking(token, body, out var stateJson);
                if (!success)
                {
                    return Results.Json(new { error }, statusCode: statusCode);
                }

                var responseJson = $"{{\"result\":{JsonSerializer.Serialize(result)},\"state\":{stateJson}}}";
                return Results.Content(responseJson, "application/json");
            }
        }

        // 2. Production modular booking request
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var request = body.Deserialize<CreateBookingRequest>(options);
        if (request is null)
        {
            return Results.BadRequest(new { message = "Invalid booking request payload." });
        }

        var customerId = userContext.UserId ?? IdentitySeedService.DemoClientId;

        var package = await dbContext.Set<ServicePackage>()
            .Include(p => p.AddOns)
            .FirstOrDefaultAsync(p => p.Id == request.PackageId && p.StudioId == request.StudioId, cancellationToken);

        if (package is null)
        {
            return Results.BadRequest(new { message = "Selected package is not available for this studio." });
        }

        var addOnsTotal = Money.Zero(package.Price.Currency);
        if (request.SelectedAddOnIds != null && request.SelectedAddOnIds.Any())
        {
            var selectedAddOns = package.AddOns.Where(a => request.SelectedAddOnIds.Contains(a.Id)).ToList();
            foreach (var addOn in selectedAddOns)
            {
                addOnsTotal = addOnsTotal + addOn.Price;
            }
        }

        var source = Enum.TryParse<BookingSource>(request.Source, true, out var parsedSource) && parsedSource != BookingSource.External
            ? parsedSource
            : BookingSource.Marketplace;

        var booking = Booking.Create(
            customerUserId: customerId,
            studioId: request.StudioId,
            packageId: package.Id,
            packageName: package.Name,
            packagePrice: package.Price,
            addOnsTotal: addOnsTotal,
            shootDate: request.ShootDate,
            shootTime: request.ShootTime,
            locationAddress: request.LocationAddress,
            notes: request.Notes,
            source: source
        );

        var studio = await dbContext.Set<Studio>().AsNoTracking().FirstOrDefaultAsync(s => s.Id == request.StudioId, cancellationToken);
        var customer = await dbContext.Set<User>().AsNoTracking().FirstOrDefaultAsync(u => u.Id == customerId, cancellationToken);

        dbContext.Set<Booking>().Add(booking);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Created($"/api/bookings/{booking.Id}", MapToDto(booking, studio, customer));
    }

    public static BookingDto MapToDto(Booking b, Studio? studio = null, User? customer = null)
    {
        var financials = new BookingFinancialsDto(
            b.PackagePrice.AmountMinorUnits,
            b.PackagePrice.AmountMajor,
            b.AddOnsTotal.AmountMinorUnits,
            b.AddOnsTotal.AmountMajor,
            b.Subtotal.AmountMinorUnits,
            b.Subtotal.AmountMajor,
            b.CommissionRatePercentage,
            b.CommissionAmount.AmountMinorUnits,
            b.CommissionAmount.AmountMajor,
            b.StudioEarnings.AmountMinorUnits,
            b.StudioEarnings.AmountMajor,
            b.DepositPercentage,
            b.DepositRequired.AmountMinorUnits,
            b.DepositRequired.AmountMajor,
            b.DepositPaid.AmountMinorUnits,
            b.DepositPaid.AmountMajor,
            b.BalanceRemaining.AmountMinorUnits,
            b.BalanceRemaining.AmountMajor,
            b.Subtotal.Currency
        );

        // Reveal studio direct contact details ONLY once booking has a confirmed deposit / active production
        bool revealStudioContact = b.Status is BookingStatus.Confirmed or BookingStatus.InProgress or BookingStatus.Delivered or BookingStatus.Completed;
        var customerName = !string.IsNullOrWhiteSpace(b.ExternalClientName)
            ? b.ExternalClientName
            : customer is not null ? $"{customer.FirstName} {customer.LastName}".Trim() : null;
        var customerEmail = !string.IsNullOrWhiteSpace(b.ExternalClientEmail) ? b.ExternalClientEmail : customer?.Email;
        var customerPhone = !string.IsNullOrWhiteSpace(b.ExternalClientPhone) ? b.ExternalClientPhone : customer?.PhoneNumber;

        return new BookingDto(
            b.Id,
            b.Reference,
            b.CustomerUserId,
            b.StudioId,
            b.PackageId,
            b.PackageName,
            b.ShootDate,
            b.ShootTime,
            b.LocationAddress,
            b.Notes,
            b.Status.ToString(),
            financials,
            b.CreatedAtUtc,
            b.ConfirmedAtUtc,
            b.CompletedAtUtc,
            b.CancelledAtUtc,
            b.CancellationReason,
            b.Source.ToString(),
            studio?.Name,
            studio?.Slug,
            revealStudioContact ? studio?.ContactPhone : null,
            studio?.City,
            revealStudioContact ? studio?.Address : null,
            customerName,
            customerEmail,
            customerPhone
        );
    }
}
