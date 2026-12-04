using Lensora.Modules.Identity.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Lensora.Modules.Identity.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services)
    {
        services.AddSingleton<IPasswordHasherService, PasswordHasherService>();
        return services;
    }
}
