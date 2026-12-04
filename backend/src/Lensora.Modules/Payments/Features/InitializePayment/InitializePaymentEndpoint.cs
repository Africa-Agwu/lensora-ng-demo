using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Payments.Contracts;
using Lensora.Modules.Payments.Domain;
using Lensora.Modules.Payments.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Payments.Features.InitializePayment;

public static class InitializePaymentEndpoint
{
    [WolverinePost("/api/payments/initialize")]
    public static async Task<IResult> Post(
        InitializePaymentRequest request,
        LensoraDbContext dbContext,
        IPaymentGateway paymentGateway,
        CancellationToken cancellationToken)
    {
        var booking = await dbContext.Set<Booking>()
            .FirstOrDefaultAsync(b => b.Id == request.BookingId, cancellationToken);

        if (booking is null)
        {
            return Results.NotFound(new { message = $"Booking with ID '{request.BookingId}' not found." });
        }

        if (booking.Status != BookingStatus.PendingPayment)
        {
            return Results.BadRequest(new { message = $"Booking is in status '{booking.Status}' and cannot be paid." });
        }

        var customer = await dbContext.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == booking.CustomerUserId, cancellationToken);

        var customerEmail = customer?.Email ?? "client@lensora.com";

        var depositAmount = booking.DepositRequired;

        var initResult = await paymentGateway.InitializePaymentAsync(
            booking.Id,
            depositAmount,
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
            depositAmount,
            initResult.Reference,
            PaymentGatewayType.Paystack
        );

        dbContext.Set<PaymentTransaction>().Add(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Ok(new InitializePaymentResponse(
            Success: true,
            Reference: initResult.Reference,
            CheckoutUrl: initResult.CheckoutUrl,
            AmountMinorUnits: depositAmount.AmountMinorUnits,
            AmountMajor: depositAmount.AmountMajor,
            Currency: depositAmount.Currency
        ));
    }
}
