using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Payments.Contracts;
using Lensora.Modules.Payments.Domain;
using Lensora.Modules.Payments.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Payments.Features.InitializeBalance;

public static class InitializeBalancePaymentEndpoint
{
    [WolverinePost("/api/payments/initialize-balance")]
    public static async Task<IResult> Post(
        InitializePaymentRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IPaymentGateway paymentGateway,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        var booking = await dbContext.Set<Booking>()
            .FirstOrDefaultAsync(b => b.Id == request.BookingId, cancellationToken);

        if (booking is null)
        {
            return Results.NotFound(new { message = $"Booking with ID '{request.BookingId}' not found." });
        }

        if (booking.CustomerUserId != userId)
        {
            return Results.Forbid();
        }

        if (booking.Status == BookingStatus.Cancelled || booking.Status == BookingStatus.PendingPayment || booking.Status == BookingStatus.Draft)
        {
            return Results.BadRequest(new { message = $"Pay the initial deposit before settling balance (current status: '{booking.Status}')." });
        }

        if (booking.BalanceRemaining.AmountMinorUnits <= 0)
        {
            return Results.BadRequest(new { message = "Booking balance is already fully paid." });
        }

        var customer = await dbContext.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == booking.CustomerUserId, cancellationToken);

        var customerEmail = customer?.Email ?? "client@lensora.com";
        var balanceAmount = booking.BalanceRemaining;

        var initResult = await paymentGateway.InitializePaymentAsync(
            booking.Id,
            balanceAmount,
            customerEmail,
            request.CallbackUrl,
            cancellationToken
        );

        if (!initResult.Success)
        {
            return Results.BadRequest(new { message = initResult.ErrorMessage ?? "Payment gateway initialization failed." });
        }

        var transaction = PaymentTransaction.Create(
            booking.Id,
            balanceAmount,
            initResult.Reference,
            PaymentGatewayType.Paystack,
            purpose: PaymentPurpose.Balance
        );

        dbContext.Set<PaymentTransaction>().Add(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Ok(new InitializePaymentResponse(
            Success: true,
            Reference: initResult.Reference,
            CheckoutUrl: initResult.CheckoutUrl,
            AmountMinorUnits: balanceAmount.AmountMinorUnits,
            AmountMajor: balanceAmount.AmountMajor,
            Currency: balanceAmount.Currency
        ));
    }
}
