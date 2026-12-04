using System.Text.Json;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Messaging.Contracts;
using Lensora.Modules.Messaging.Domain;
using Lensora.Modules.Studios.Domain;
using Lensora.SharedKernel.Contracts;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Wolverine.Http;

namespace Lensora.Modules.Messaging.Features.SendMessage;

public static class SendMessageEndpoint
{
    [WolverinePost("/api/messages")]
    public static async Task<IResult> Post(
        JsonElement body,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IUserContext userContext,
        IMessageBus bus,
        IRealtimeDispatcher realtime,
        CancellationToken cancellationToken)
    {
        // 1. Check if this is a demo state message (which sends "receiverId" without StudioId)
        if (body.TryGetProperty("receiverId", out var rProp))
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
                var receiverId = rProp.GetString() ?? "";
                var content = body.TryGetProperty("content", out var cProp) ? cProp.GetString() ?? "" : "";
                var (success, error, statusCode) = demoService.SendMessage(token, receiverId, content, out var stateJson);
                if (!success)
                {
                    return Results.Json(new { error }, statusCode: statusCode);
                }

                var responseJson = $"{{\"result\":null,\"state\":{stateJson}}}";
                return Results.Content(responseJson, "application/json");
            }
        }

        // 2. Production modular message request
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var request = body.Deserialize<SendMessageRequest>(options);
        if (request is null || string.IsNullOrWhiteSpace(request.Content))
        {
            return Results.BadRequest(new { message = "Invalid or empty message payload." });
        }

        var currentUserId = userContext.UserId ?? IdentitySeedService.DemoClientId;

        var studio = await dbContext.Set<Studio>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.StudioId, cancellationToken);

        if (studio is null)
        {
            return Results.NotFound(new { message = $"Studio with ID '{request.StudioId}' not found." });
        }

        bool isStudioStaff = studio.OwnerUserId == currentUserId ||
            await dbContext.Set<StudioMember>()
                .AsNoTracking()
                .AnyAsync(m => m.StudioId == studio.Id && m.UserId == currentUserId, cancellationToken);
        string senderRole = isStudioStaff ? "Studio" : "Customer";

        MessageThread? thread = null;
        if (request.ThreadId.HasValue)
        {
            thread = await dbContext.Set<MessageThread>()
                .Include(t => t.Messages)
                .FirstOrDefaultAsync(t => t.Id == request.ThreadId.Value, cancellationToken);
        }

        if (thread is null)
        {
            var customerUserId = isStudioStaff
                ? (request.RecipientUserId ?? IdentitySeedService.DemoClientId)
                : currentUserId;

            thread = await dbContext.Set<MessageThread>()
                .Include(t => t.Messages)
                .FirstOrDefaultAsync(t => t.StudioId == request.StudioId && t.CustomerUserId == customerUserId, cancellationToken);

            if (thread is null)
            {
                thread = MessageThread.Create(
                    studioId: request.StudioId,
                    customerUserId: customerUserId,
                    subject: $"Inquiry for {studio.Name}",
                    bookingId: request.BookingId
                );
                dbContext.Set<MessageThread>().Add(thread);
            }
        }

        var message = thread.AddMessage(currentUserId, senderRole, request.Content.Trim());
        dbContext.Set<Message>().Add(message);
        await dbContext.SaveChangesAsync(cancellationToken);

        var senderUser = await dbContext.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUserId, cancellationToken);
        var senderName = isStudioStaff
            ? studio.Name
            : (senderUser?.FullName ?? "Client");
        var recipientUserId = isStudioStaff ? thread.CustomerUserId : studio.OwnerUserId;

        await bus.InvokeAsync(new MessageSentEvent(
            recipientUserId,
            currentUserId,
            senderName,
            studio.Name,
            thread.Id,
            message.Content), cancellationToken);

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

        var customerUser = thread.CustomerUserId == currentUserId
            ? senderUser
            : await dbContext.Set<User>().AsNoTracking().FirstOrDefaultAsync(u => u.Id == thread.CustomerUserId, cancellationToken);

        var threadDto = new MessageThreadDto(
            thread.Id,
            thread.StudioId,
            studio.Name,
            thread.CustomerUserId,
            customerUser?.FullName ?? "Client",
            thread.BookingId,
            thread.Subject,
            thread.LastMessageAtUtc,
            dto
        );

        var realtimePayload = new { message = dto, thread = threadDto };
        await realtime.SendMessageToUserAsync(recipientUserId, realtimePayload, cancellationToken);
        if (recipientUserId != currentUserId)
        {
            await realtime.SendMessageToUserAsync(currentUserId, realtimePayload, cancellationToken);
        }

        return Results.Created($"/api/messages/{message.Id}", dto);
    }
}
