using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Messaging.Contracts;
using Lensora.Modules.Messaging.Domain;
using Lensora.Modules.Studios.Domain;
using Lensora.SharedKernel.Contracts;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Messaging.Features.EditMessage;

public static class EditMessageEndpoint
{
    [WolverinePut("/api/messages/{id:guid}")]
    public static async Task<IResult> Put(
        Guid id,
        EditMessageRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IDateTimeProvider dateTimeProvider,
        IRealtimeDispatcher realtime,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var currentUserId))
        {
            return Results.Unauthorized();
        }

        if (request is null || string.IsNullOrWhiteSpace(request.Content))
        {
            return Results.BadRequest(new { message = "Edited message content cannot be empty." });
        }

        var message = await dbContext.Set<Message>()
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (message is null)
        {
            return Results.NotFound(new { message = $"Message '{id}' was not found." });
        }

        if (message.SenderUserId != currentUserId)
        {
            return Results.Forbid();
        }

        var nowUtc = dateTimeProvider.UtcNow;
        if (!message.CanEdit(nowUtc))
        {
            return Results.BadRequest(new
            {
                message = "Messages can only be edited within 10 minutes of sending."
            });
        }

        message.EditContent(request.Content, nowUtc);
        await dbContext.SaveChangesAsync(cancellationToken);

        var thread = await dbContext.Set<MessageThread>()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == message.ThreadId, cancellationToken);

        var dto = new MessageDto(
            message.Id,
            message.ThreadId,
            message.SenderUserId,
            message.SenderRole,
            message.Content,
            message.ReadAtUtc,
            message.CreatedAtUtc,
            message.EditedAtUtc
        );

        if (thread is not null)
        {
            var studio = await dbContext.Set<Studio>()
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == thread.StudioId, cancellationToken);

            var recipientUserId = thread.CustomerUserId == currentUserId
                ? (studio?.OwnerUserId ?? Guid.Empty)
                : thread.CustomerUserId;

            var payload = new { message = dto };
            if (recipientUserId != Guid.Empty)
            {
                await realtime.SendMessageUpdatedToUserAsync(recipientUserId, payload, cancellationToken);
            }
            if (recipientUserId != currentUserId)
            {
                await realtime.SendMessageUpdatedToUserAsync(currentUserId, payload, cancellationToken);
            }
        }

        return Results.Ok(dto);
    }
}
