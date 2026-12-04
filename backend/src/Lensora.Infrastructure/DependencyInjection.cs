using Lensora.Infrastructure.Persistence;
using Lensora.SharedKernel.Primitives;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Lensora.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Time Provider
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        // 2. Database Context (Configurable provider: PostgreSQL default, Sqlite for testing/dev)
        var dbProvider = configuration["DatabaseProvider"] ?? "PostgreSQL";
        var connectionString = configuration.GetConnectionString("LensoraDb");

        services.AddDbContext<LensoraDbContext>(options =>
        {
            if (dbProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlite(connectionString ?? "DataSource=:memory:");
            }
            else
            {
                var pgConnection = connectionString
                    ?? "Host=localhost;Port=5432;Database=lensora;Username=postgres;Password=postgres";

                options.UseNpgsql(pgConnection, npgsqlOptions =>
                {
                    npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "public");
                    npgsqlOptions.EnableRetryOnFailure(maxRetryCount: 3);
                });
            }
        });

        // 3. Health Checks
        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy("Lensora service is running."), tags: new[] { "live" });

        // 4. OpenTelemetry Tracing & Metrics
        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(serviceName: "Lensora.Api"))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation();
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation();
            });

        return services;
    }
}
