using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Messaging.Contracts;
using Lensora.Modules.Messaging.Domain;
using Lensora.Modules.Studios.Domain;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Messaging.Features.GetThreads;

public static class GetThreadsEndpoint
{
    [WolverineGet("/api/messages/threads")]
    public static async Task<IResult> Get(
        LensoraDbContext dbContext,
        IUserContext userContext,
        CancellationToken cancellationToken)
    {
        var currentUserId = userContext.UserId ?? IdentitySeedService.DemoClientId;

        var ownedStudioIds = await dbContext.Set<Studio>()
            .AsNoTracking()
            .Where(s => s.OwnerUserId == currentUserId)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var threads = await dbContext.Set<MessageThread>()
            .AsNoTracking()
            .Include(t => t.Messages)
            .Where(t => t.CustomerUserId == currentUserId || ownedStudioIds.Contains(t.StudioId))
            .OrderByDescending(t => t.LastMessageAtUtc)
            .ToListAsync(cancellationToken);

        var studioIds = threads.Select(t => t.StudioId).Distinct().ToList();
        var customerIds = threads.Select(t => t.CustomerUserId).Distinct().ToList();

        var studios = await dbContext.Set<Studio>()
            .AsNoTracking()
            .Where(s => studioIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, s => s.Name, cancellationToken);

        var users = await dbContext.Set<User>()
            .AsNoTracking()
            .Where(u => customerIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => $"{u.FirstName} {u.LastName}", cancellationToken);

        var dtos = threads.Select(t =>
        {
            var latest = t.Messages.OrderByDescending(m => m.CreatedAtUtc).FirstOrDefault();
            MessageDto? latestDto = latest is null ? null : new MessageDto(
                latest.Id,
                latest.ThreadId,
                latest.SenderUserId,
                latest.SenderRole,
                latest.Content,
                latest.ReadAtUtc,
                latest.CreatedAtUtc,
                latest.EditedAtUtc
            );

            return new MessageThreadDto(
                t.Id,
                t.StudioId,
                studios.GetValueOrDefault(t.StudioId, "Studio"),
                t.CustomerUserId,
                users.GetValueOrDefault(t.CustomerUserId, "Client"),
                t.BookingId,
                t.Subject,
                t.LastMessageAtUtc,
                latestDto
            );
        }).ToList();

        return Results.Ok(dtos);
    }
}
