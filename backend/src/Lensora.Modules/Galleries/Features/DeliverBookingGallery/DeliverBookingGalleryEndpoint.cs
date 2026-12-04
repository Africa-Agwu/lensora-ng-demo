using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Bookings.Domain;
using Lensora.Modules.Galleries.Contracts;
using Lensora.Modules.Galleries.Domain;
using Lensora.Modules.Galleries.Features.GetGalleries;
using Lensora.Modules.Notifications.Contracts;
using Lensora.Modules.Notifications.Domain;
using Lensora.Modules.Studios.Domain;
using Lensora.SharedKernel.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Galleries.Features.DeliverBookingGallery;

public static class DeliverBookingGalleryEndpoint
{
    [WolverinePost("/api/galleries/deliver")]
    public static async Task<IResult> Post(
        DeliverBookingGalleryRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IRealtimeDispatcher realtime,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        if (request.Items is null || request.Items.Count == 0)
        {
            return Results.BadRequest(new { message = "Add at least one delivered photo or video item." });
        }

        var booking = await dbContext.Set<Booking>()
            .FirstOrDefaultAsync(b => b.Id == request.BookingId, cancellationToken);

        if (booking is null)
        {
            return Results.NotFound(new { message = $"Booking with ID '{request.BookingId}' not found." });
        }

        var studio = await dbContext.Set<Studio>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == booking.StudioId, cancellationToken);

        if (studio is null)
        {
            return Results.NotFound(new { message = "Associated studio was not found." });
        }

        bool isAuthorizedStudioStaff = studio.OwnerUserId == userId ||
            await dbContext.Set<StudioMember>()
                .AsNoTracking()
                .AnyAsync(m => m.StudioId == studio.Id && m.UserId == userId && (m.Role == StudioMemberRole.Owner || m.Role == StudioMemberRole.Manager), cancellationToken);

        if (!isAuthorizedStudioStaff)
        {
            return Results.Forbid();
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            return Results.BadRequest(new { message = "Cannot deliver a gallery for a cancelled booking." });
        }

        var galleryTitle = string.IsNullOrWhiteSpace(request.Title)
            ? $"{booking.PackageName} — {booking.ShootDate:MMM dd, yyyy}"
            : request.Title.Trim();

        var firstItem = request.Items[0];
        var coverUrl = !string.IsNullOrWhiteSpace(request.CoverImageUrl)
            ? request.CoverImageUrl.Trim()
            : (!string.IsNullOrWhiteSpace(firstItem.ThumbnailUrl) ? firstItem.ThumbnailUrl!.Trim() : firstItem.MediaUrl.Trim());

        var shortSuffix = Guid.NewGuid().ToString("N")[..6];
        var slug = $"{studio.Slug}-{booking.Reference.ToLowerInvariant()}-{shortSuffix}";

        var gallery = Gallery.Create(
            studioId: studio.Id,
            title: galleryTitle,
            slug: slug,
            coverImageUrl: coverUrl,
            customerUserId: booking.CustomerUserId,
            shootDate: booking.ShootDate,
            bookingId: booking.Id
        );

        for (int i = 0; i < request.Items.Count; i++)
        {
            var item = request.Items[i];
            if (string.IsNullOrWhiteSpace(item.MediaUrl)) continue;
            var itemTitle = string.IsNullOrWhiteSpace(item.Title) ? $"Proof #{i + 1}" : item.Title.Trim();
            var thumb = string.IsNullOrWhiteSpace(item.ThumbnailUrl) ? item.MediaUrl.Trim() : item.ThumbnailUrl.Trim();
            gallery.AddMedia(
                title: itemTitle,
                mediaUrl: item.MediaUrl.Trim(),
                thumbnailUrl: thumb,
                aspectRatio: string.IsNullOrWhiteSpace(item.AspectRatio) ? "landscape" : item.AspectRatio.Trim(),
                category: string.IsNullOrWhiteSpace(item.Category) ? "Delivered Proof" : item.Category.Trim(),
                sortOrder: i + 1
            );
        }

        if (gallery.Media.Count == 0)
        {
            return Results.BadRequest(new { message = "Provide valid media URLs for the delivered gallery." });
        }

        var targetStatus = request.MarkBookingCompleted ? BookingStatus.Completed : BookingStatus.Delivered;
        if (booking.Status != BookingStatus.Completed)
        {
            booking.TransitionTo(targetStatus);
        }

        dbContext.Set<Gallery>().Add(gallery);

        Notification? createdNotif = null;
        if (booking.CustomerUserId != studio.OwnerUserId)
        {
            createdNotif = Notification.Create(
                recipientUserId: booking.CustomerUserId,
                category: NotificationCategory.Gallery,
                title: "Your shoot gallery is ready!",
                body: $"{studio.Name} delivered {gallery.Media.Count} high-resolution proofs for {booking.PackageName} ({booking.Reference}).",
                actionUrl: "/bookings",
                referenceId: gallery.Id
            );
            dbContext.Set<Notification>().Add(createdNotif);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        if (createdNotif is not null)
        {
            var unreadCount = await dbContext.Set<Notification>()
                .AsNoTracking()
                .CountAsync(n => n.RecipientUserId == booking.CustomerUserId && !n.IsRead, cancellationToken);
            var notifDto = new NotificationDto(
                createdNotif.Id,
                createdNotif.Category.ToString(),
                createdNotif.Channel.ToString(),
                createdNotif.Title,
                createdNotif.Body,
                createdNotif.ActionUrl,
                createdNotif.ReferenceId,
                createdNotif.IsRead,
                createdNotif.ReadAtUtc,
                createdNotif.CreatedAtUtc
            );
            await realtime.SendNotificationToUserAsync(
                booking.CustomerUserId,
                new { notification = notifDto, unreadCount },
                cancellationToken);
        }

        return Results.Created($"/api/galleries/{gallery.Slug}", GetGalleriesEndpoint.MapToDto(gallery));
    }
}
