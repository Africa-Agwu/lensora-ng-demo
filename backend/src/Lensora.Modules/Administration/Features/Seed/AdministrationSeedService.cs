using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Administration.Domain;
using Lensora.Modules.Identity.Features.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Administration.Features.Seed;

public static class AdministrationSeedService
{
    public static async Task SeedAsync(LensoraDbContext dbContext, ILogger logger)
    {
        if (await dbContext.Set<PlatformSetting>().AnyAsync()) return;

        logger.LogInformation("Seeding default Lensora platform settings...");

        dbContext.Set<PlatformSetting>().AddRange(
            PlatformSetting.Create("DefaultCommissionPercentage", "12.0", "Default marketplace platform commission percentage for Starter studios.", IdentitySeedService.DemoAdminId),
            PlatformSetting.Create("DefaultDepositPercentage", "35.0", "Required upfront booking deposit percentage.", IdentitySeedService.DemoAdminId),
            PlatformSetting.Create("DefaultCurrency", "NGN", "Primary marketplace settlement currency.", IdentitySeedService.DemoAdminId),
            PlatformSetting.Create("MaintenanceMode", "false", "When true, pauses new public bookings across the marketplace.", IdentitySeedService.DemoAdminId));

        dbContext.Set<AuditLog>().Add(AuditLog.Record(
            IdentitySeedService.DemoAdminId,
            "admin@lensora.com",
            "PlatformInitialized",
            "Platform",
            "Lensora",
            "{\"version\":\"1.0.0\"}"));

        await dbContext.SaveChangesAsync();
        logger.LogInformation("Administration seed completed successfully.");
    }
}
