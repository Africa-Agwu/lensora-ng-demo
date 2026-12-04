using Lensora.SharedKernel.Primitives;
using Wolverine.Http;

namespace Lensora.Api.Features.System;

public record GetSystemStatusQuery;

public record SystemStatusResponse(
    bool Ok,
    string Service,
    string Version,
    string Environment,
    DateTime TimestampUtc,
    string Storage);

public static class GetSystemStatusEndpoint
{
    [WolverineGet("/api/health")]
    public static SystemStatusResponse Handle(
        GetSystemStatusQuery query,
        IDateTimeProvider dateTimeProvider,
        IHostEnvironment env)
    {
        return new SystemStatusResponse(
            Ok: true,
            Service: "Lensora API",
            Version: "1.0.0",
            Environment: env.EnvironmentName,
            TimestampUtc: dateTimeProvider.UtcNow,
            Storage: "PostgreSQL (Modular Monolith)"
        );
    }
}
