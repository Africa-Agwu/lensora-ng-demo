using Lensora.Api.Hubs;
using Lensora.SharedKernel.Contracts;
using Microsoft.AspNetCore.SignalR;

namespace Lensora.Api.Services;

public sealed class SignalRRealtimeDispatcher : IRealtimeDispatcher
{
    private readonly IHubContext<LensoraRealtimeHub> _hubContext;

    public SignalRRealtimeDispatcher(IHubContext<LensoraRealtimeHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task SendMessageToUserAsync(Guid userId, object payload, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty) return Task.CompletedTask;
        return _hubContext.Clients
            .Group(LensoraRealtimeHub.UserGroup(userId))
            .SendAsync("MessageReceived", payload, cancellationToken);
    }

    public Task SendMessageUpdatedToUserAsync(Guid userId, object payload, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty) return Task.CompletedTask;
        return _hubContext.Clients
            .Group(LensoraRealtimeHub.UserGroup(userId))
            .SendAsync("MessageUpdated", payload, cancellationToken);
    }

    public Task SendNotificationToUserAsync(Guid userId, object payload, CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty) return Task.CompletedTask;
        return _hubContext.Clients
            .Group(LensoraRealtimeHub.UserGroup(userId))
            .SendAsync("NotificationReceived", payload, cancellationToken);
    }
}
