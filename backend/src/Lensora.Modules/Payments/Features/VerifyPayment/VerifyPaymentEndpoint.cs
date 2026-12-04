using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Notifications.Contracts;
using Lensora.Modules.Notifications.Domain;
using Lensora.Modules.Payments.Contracts;
using Lensora.Modules.Payments.Domain;
using Lensora.Modules.Payments.Services;
using Lensora.Modules.Studios.Domain;
using Lensora.SharedKernel.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Payments.Features.VerifyPayment;

public static class VerifyPaymentEndpoint
{
    [WolverinePost("/api/payments/verify")]
    public static async Task<IResult> Post(
        VerifyPaymentRequest request,
        LensoraDbContext dbContext,
        IPaymentGateway paymentGateway,
        IRealtimeDispatcher realtime,
        CancellationToken cancellationToken)
    {
        var transaction = await dbContext.Set<PaymentTransaction>()
            .FirstOrDefaultAsync(t => t.Reference == request.Reference, cancellationToken);

        if (transaction is null)
        {
            return Results.NotFound(new { message = $"Transaction with reference '{request.Reference}' not found." });
        }

        var booking = await dbContext.Set<Booking>()
            .FirstOrDefaultAsync(b => b.Id == transaction.BookingId, cancellationToken);

        if (booking is null)
        {
            return Results.NotFound(new { message = $"Booking for transaction '{request.Reference}' not found." });
        }

        if (transaction.Status == PaymentStatus.Successful)
        {
            return Results.Ok(new VerifyPaymentResponse(
                Success: true,
                Reference: transaction.Reference,
                Status: "Successful",
                BookingId: booking.Id,
                AmountMinorUnits: transaction.Amount.AmountMinorUnits,
                AmountMajor: transaction.Amount.AmountMajor,
                Currency: transaction.Amount.Currency
            ));
        }

        var verifyResult = await paymentGateway.VerifyPaymentAsync(request.Reference, cancellationToken);

        if (!verifyResult.Success)
        {
            transaction.MarkFailed();
            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.BadRequest(new { message = verifyResult.ErrorMessage ?? "Payment verification failed." });
        }

        // Mark transaction successful
        transaction.MarkSuccessful(verifyResult.GatewayTransactionId);

        var studio = await dbContext.Set<Studio>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == booking.StudioId, cancellationToken);

        bool isBalanceSettlement = transaction.Purpose == PaymentPurpose.Balance
            || (booking.Status != BookingStatus.PendingPayment && booking.Status != BookingStatus.Draft);

        Notification? createdStudioNotification = null;

        if (isBalanceSettlement)
        {
            booking.PayBalance(transaction.Amount, transaction.Reference);

            var balanceEscrowEntry = LedgerEntry.Create(
                booking.Id,
                transaction.Id,
                LedgerAccount.ClientEscrow,
                LedgerEntryDirection.Credit,
                transaction.Amount,
                $"Remaining balance settled for booking {booking.Reference}"
            );
            dbContext.Set<LedgerEntry>().Add(balanceEscrowEntry);

            if (studio is not null)
            {
                createdStudioNotification = Notification.Create(
                    studio.OwnerUserId,
                    NotificationCategory.Payment,
                    "Client settled remaining balance",
                    $"₦{transaction.Amount.AmountMajor:N0} balance paid for {booking.PackageName} ({booking.Reference}).",
                    "/dashboard/bookings",
                    booking.Id
                );
                dbContext.Set<Notification>().Add(createdStudioNotification);
            }
        }
        else
        {
            // Confirm booking deposit
            booking.ConfirmPayment(transaction.Amount, transaction.Reference);

            // Write ledger entries (Double-entry accounting record)
            var escrowEntry = LedgerEntry.Create(
                booking.Id,
                transaction.Id,
                LedgerAccount.ClientEscrow,
                LedgerEntryDirection.Credit,
                transaction.Amount,
                $"35% deposit collected for booking {booking.Reference}"
            );

            var commissionEntry = LedgerEntry.Create(
                booking.Id,
                transaction.Id,
                LedgerAccount.PlatformCommission,
                LedgerEntryDirection.Credit,
                booking.CommissionAmount,
                $"{booking.CommissionRatePercentage:0.#}% platform marketplace commission on booking {booking.Reference}"
            );

            var studioPayableEntry = LedgerEntry.Create(
                booking.Id,
                transaction.Id,
                LedgerAccount.StudioPayable,
                LedgerEntryDirection.Credit,
                booking.StudioEarnings,
                $"Studio net payable after completion for booking {booking.Reference}"
            );

            dbContext.Set<LedgerEntry>().AddRange(escrowEntry, commissionEntry, studioPayableEntry);

            if (studio is not null)
            {
                createdStudioNotification = Notification.Create(
                    studio.OwnerUserId,
                    NotificationCategory.Booking,
                    "New booking deposit confirmed",
                    $"₦{transaction.Amount.AmountMajor:N0} deposit received for {booking.PackageName} ({booking.Reference}).",
                    "/dashboard/bookings",
                    booking.Id
                );
                dbContext.Set<Notification>().Add(createdStudioNotification);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        if (createdStudioNotification is not null && studio is not null)
        {
            var unreadCount = await dbContext.Set<Notification>()
                .AsNoTracking()
                .CountAsync(n => n.RecipientUserId == studio.OwnerUserId && !n.IsRead, cancellationToken);
            var notifDto = new NotificationDto(
                createdStudioNotification.Id,
                createdStudioNotification.Category.ToString(),
                createdStudioNotification.Channel.ToString(),
                createdStudioNotification.Title,
                createdStudioNotification.Body,
                createdStudioNotification.ActionUrl,
                createdStudioNotification.ReferenceId,
                createdStudioNotification.IsRead,
                createdStudioNotification.ReadAtUtc,
                createdStudioNotification.CreatedAtUtc
            );
            await realtime.SendNotificationToUserAsync(
                studio.OwnerUserId,
                new { notification = notifDto, unreadCount },
                cancellationToken);
        }

        return Results.Ok(new VerifyPaymentResponse(
            Success: true,
            Reference: transaction.Reference,
            Status: "Successful",
            BookingId: booking.Id,
            AmountMinorUnits: transaction.Amount.AmountMinorUnits,
            AmountMajor: transaction.Amount.AmountMajor,
            Currency: transaction.Amount.Currency
        ));
    }
}
