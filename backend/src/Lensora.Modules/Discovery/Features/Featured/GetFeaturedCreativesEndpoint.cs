using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Discovery.Contracts;
using Lensora.Modules.Discovery.Features.Search;
using Microsoft.AspNetCore.Http;
using Wolverine.Http;

namespace Lensora.Modules.Discovery.Features.Featured;

public static class GetFeaturedCreativesEndpoint
{
    [WolverineGet("/api/discovery/featured")]
    public static async Task<IResult> Get(
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        // Re-use SearchCreativesEndpoint logic with verifiedOnly = true and limit 6
        return await SearchCreativesEndpoint.Search(
            query: null,
            city: null,
            category: null,
            verifiedOnly: true,
            page: 1,
            pageSize: 6,
            dbContext,
            cancellationToken
        );
    }
}
