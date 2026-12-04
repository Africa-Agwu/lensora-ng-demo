namespace Lensora.SharedKernel.Contracts;

public interface IRealtimeDispatcher
{
    Task SendMessageToUserAsync(Guid userId, object payload, CancellationToken cancellationToken = default);
    Task SendMessageUpdatedToUserAsync(Guid userId, object payload, CancellationToken cancellationToken = default);
    Task SendNotificationToUserAsync(Guid userId, object payload, CancellationToken cancellationToken = default);
}
