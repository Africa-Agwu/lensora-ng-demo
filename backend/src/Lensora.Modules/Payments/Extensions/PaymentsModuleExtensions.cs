using Lensora.Modules.Payments.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Lensora.Modules.Payments.Extensions;

public static class PaymentsModuleExtensions
{
    public static IServiceCollection AddPaymentsModule(this IServiceCollection services)
    {
        services.AddHttpClient<IPaymentGateway, PaystackPaymentGateway>();
        return services;
    }
}
