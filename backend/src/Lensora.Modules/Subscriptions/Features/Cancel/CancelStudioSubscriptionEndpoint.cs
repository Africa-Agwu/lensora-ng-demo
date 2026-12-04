using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Subscriptions.Contracts;
using Lensora.Modules.Subscriptions.Domain;
using Lensora.Modules.Subscriptions.Features.GetMySubscription;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Subscriptions.Features.Cancel;

public static class CancelStudioSubscriptionEndpoint
{
    [WolverinePost("/api/subscriptions/cancel")]
    public static async Task<IResult> Post(
        CancelSubscriptionRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IDateTimeProvider dateTimeProvider,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        var studio = await GetMyStudioSubscriptionEndpoint.ResolveOwnedStudioAsync(userId, dbContext, cancellationToken);
        if (studio is null)
        {
            return Results.Forbid();
        }

        var subscription = await dbContext.Set<StudioSubscription>()
            .FirstOrDefaultAsync(s => s.StudioId == studio.Id, cancellationToken);

        if (subscription is null)
        {
            return Results.NotFound(new { message = "No active studio subscription found." });
        }

        subscription.Cancel(request.Immediate, dateTimeProvider.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);

        var dto = await GetMyStudioSubscriptionEndpoint.BuildDtoAsync(subscription, dbContext, cancellationToken);
        return Results.Ok(dto);
    }
}
