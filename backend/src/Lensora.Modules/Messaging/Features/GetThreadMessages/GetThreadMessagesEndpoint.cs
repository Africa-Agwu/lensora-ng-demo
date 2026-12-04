using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Messaging.Contracts;
using Lensora.Modules.Messaging.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Messaging.Features.GetThreadMessages;

public static class GetThreadMessagesEndpoint
{
    [WolverineGet("/api/messages/threads/{threadId:guid}/messages")]
    public static async Task<IResult> Get(
        Guid threadId,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var messages = await dbContext.Set<Message>()
            .AsNoTracking()
            .Where(m => m.ThreadId == threadId)
            .OrderBy(m => m.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var dtos = messages.Select(m => new MessageDto(
            m.Id,
            m.ThreadId,
            m.SenderUserId,
            m.SenderRole,
            m.Content,
            m.ReadAtUtc,
            m.CreatedAtUtc,
            m.EditedAtUtc
        )).ToList();

        return Results.Ok(dtos);
    }
}
