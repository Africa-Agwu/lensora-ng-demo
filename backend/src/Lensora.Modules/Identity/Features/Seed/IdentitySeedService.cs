using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Identity.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Identity.Features.Seed;

public static class IdentitySeedService
{
    public static readonly Guid DemoClientId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid DemoCreativeId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid DemoAdminId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static async Task SeedAsync(LensoraDbContext dbContext, IPasswordHasherService passwordHasher, ILogger logger)
    {
        var existingUsers = await dbContext.Set<User>().AnyAsync();
        if (existingUsers) return;

        logger.LogInformation("Seeding default Lensora identity accounts...");

        // 1. Client Persona (Amara Okonkwo)
        var clientUser = User.Create(
            email: "client@lensora.com",
            passwordHash: "temp",
            firstName: "Amara",
            lastName: "Okonkwo",
            role: UserRoles.Customer,
            phoneNumber: "+234 803 123 4567",
            avatarUrl: "https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=400&q=80",
            id: DemoClientId
        );
        clientUser.SetPasswordHash(passwordHasher.HashPassword(clientUser, "Password123!"));
        clientUser.ConfirmEmail();
        dbContext.Set<User>().Add(clientUser);

        // 2. Creative / Studio Owner (Adeola Balogun - Ade Visuals)
        var creativeUser = User.Create(
            email: "creative@lensora.com",
            passwordHash: "temp",
            firstName: "Adeola",
            lastName: "Balogun",
            role: UserRoles.StudioOwner,
            phoneNumber: "+234 802 987 6543",
            avatarUrl: "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&w=400&q=80",
            id: DemoCreativeId
        );
        creativeUser.SetPasswordHash(passwordHasher.HashPassword(creativeUser, "Password123!"));
        creativeUser.ConfirmEmail();
        dbContext.Set<User>().Add(creativeUser);

        // 3. Platform Admin (Lensora Admin)
        var adminUser = User.Create(
            email: "admin@lensora.com",
            passwordHash: "temp",
            firstName: "Lensora",
            lastName: "Operations",
            role: UserRoles.PlatformAdmin,
            phoneNumber: "+234 800 000 0000",
            avatarUrl: "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?auto=format&fit=crop&w=400&q=80",
            id: DemoAdminId
        );
        adminUser.SetPasswordHash(passwordHasher.HashPassword(adminUser, "Password123!"));
        adminUser.ConfirmEmail();
        dbContext.Set<User>().Add(adminUser);

        await dbContext.SaveChangesAsync();
        logger.LogInformation("Identity seed completed successfully.");
    }
}
