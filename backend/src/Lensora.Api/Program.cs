using System.Diagnostics;
using Lensora.Api.Compatibility;
using Lensora.Api.Hubs;
using Lensora.Api.Services;
using Lensora.Infrastructure;
using Lensora.Infrastructure.Persistence;
using Lensora.SharedKernel.Contracts;
using Lensora.Modules.Administration.Features.Seed;
using Lensora.Modules.Identity.Extensions;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Identity.Services;
using Lensora.Modules.Notifications.Features.Seed;
using Lensora.Modules.Studios.Extensions;
using Lensora.Modules.Studios.Features.Seed;
using Lensora.Modules.Services.Features.Seed;
using Lensora.Modules.Subscriptions.Features.Seed;
using Lensora.Modules.Availability.Features.Seed;
using Lensora.Modules.Bookings.Features.Seed;
using Lensora.Modules.Payments.Extensions;
using Lensora.Modules.Messaging.Features.Seed;
using Lensora.Modules.Galleries.Features.Seed;
using Lensora.Modules.Reviews.Features.Seed;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Wolverine;
using Wolverine.Http;

var builder = WebApplication.CreateBuilder(args);

// 1. Serilog Setup via builder.Services
builder.Services.AddSerilog((services, configuration) => configuration
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}"));

// 2. Configure Wolverine Modular Monolith Bus
builder.Host.UseWolverine(opts =>
{
    opts.ApplicationAssembly = typeof(Program).Assembly;
    opts.Discovery.IncludeAssembly(typeof(Lensora.Infrastructure.DependencyInjection).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.SharedKernel.Primitives.Entity<>).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Identity.Domain.User).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Studios.Domain.Studio).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Services.Domain.ServicePackage).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Availability.Domain.WeeklySchedule).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Discovery.Contracts.CreativeCardDto).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Bookings.Domain.Booking).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Payments.Domain.PaymentTransaction).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Messaging.Domain.MessageThread).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Galleries.Domain.Gallery).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Reviews.Domain.Review).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Subscriptions.Domain.SubscriptionPlan).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Notifications.Domain.Notification).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Lensora.Modules.Administration.Domain.AuditLog).Assembly);

    opts.CodeGeneration.AlwaysUseServiceLocationFor<LensoraDbContext>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Lensora.Modules.Payments.Services.IPaymentGateway>();

    // Turn on auto-transaction management
    opts.Policies.AutoApplyTransactions();
});

// 3. Wolverine HTTP Integration & Multipart Upload Limit (100 MB for showcase videos)
builder.Services.AddWolverineHttp();
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 100L * 1024 * 1024;
});

// 4. Infrastructure & Shared Kernel Services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddPaymentsModule();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, HttpContextUserContext>();
builder.Services.AddSingleton<DemoStateService>();
builder.Services.AddSingleton<IDemoStateService>(sp => sp.GetRequiredService<DemoStateService>());
builder.Services.AddSignalR();
builder.Services.AddSingleton<IRealtimeDispatcher, SignalRRealtimeDispatcher>();

// 5. Module Services
builder.Services.AddIdentityModule();
builder.Services.AddStudiosModule();

// 6. Authentication & Authorization (Cookie-based session)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "Lensora.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();

// 7. Error Handling & API Conventions
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
        context.ProblemDetails.Extensions["service"] = "Lensora.Api";
        var error = context.HttpContext.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
        if (error != null)
        {
            context.ProblemDetails.Detail = error.ToString();
        }
    };
});

// 8. CORS Configuration
var allowedOrigins = (builder.Configuration["LENSORA_WEB_ORIGINS"]
    ?? "http://localhost:5173,http://127.0.0.1:5173,http://localhost:5174,http://127.0.0.1:5174,http://localhost:4173")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// 9. OpenAPI / Swagger Documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi("v1", options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info.Title = "Lensora Marketplace & Studio SaaS API";
        document.Info.Version = "v1";
        document.Info.Description = "Modular Monolith API for Lensora photography & videography marketplace and studio management.";
        return Task.CompletedTask;
    });
});

var app = builder.Build();

// 10. Database Initialization & Seeding
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<LensoraDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();

    try
    {
        await dbContext.Database.EnsureCreatedAsync();
        if (dbContext.Database.IsSqlite())
        {
            await dbContext.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "studio_portfolio_items" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_studio_portfolio_items" PRIMARY KEY,
                    "StudioId" TEXT NOT NULL,
                    "Title" TEXT NOT NULL,
                    "Category" TEXT NOT NULL,
                    "MediaType" TEXT NOT NULL,
                    "MediaUrl" TEXT NOT NULL,
                    "ThumbnailUrl" TEXT NOT NULL,
                    "VideoUrl" TEXT NULL,
                    "ClientName" TEXT NULL,
                    "Year" TEXT NOT NULL,
                    "Aspect" TEXT NOT NULL,
                    "SortOrder" INTEGER NOT NULL,
                    "CreatedAtUtc" TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS "IX_studio_portfolio_items_StudioId_SortOrder_CreatedAtUtc"
                ON "studio_portfolio_items" ("StudioId", "SortOrder", "CreatedAtUtc");
                """);

            await EnsureSqliteColumnAsync(dbContext, "bookings", "Source", "TEXT NOT NULL DEFAULT 'Marketplace'");
            await EnsureSqliteColumnAsync(dbContext, "bookings", "ExternalClientName", "TEXT NULL");
            await EnsureSqliteColumnAsync(dbContext, "bookings", "ExternalClientEmail", "TEXT NULL");
            await EnsureSqliteColumnAsync(dbContext, "bookings", "ExternalClientPhone", "TEXT NULL");
            await EnsureSqliteColumnAsync(dbContext, "galleries", "BookingId", "TEXT NULL");
            await EnsureSqliteColumnAsync(dbContext, "payment_transactions", "Purpose", "TEXT NOT NULL DEFAULT 'Deposit'");
            await EnsureSqliteColumnAsync(dbContext, "messages", "EditedAtUtc", "TEXT NULL");
        }
        await IdentitySeedService.SeedAsync(dbContext, passwordHasher, logger);
        await StudioSeedService.SeedAsync(dbContext, logger);
        await ServicesSeedService.SeedAsync(dbContext, logger);
        await AvailabilitySeedService.SeedAsync(dbContext, logger);
        await BookingSeedService.SeedAsync(dbContext, logger);
        await MessagingSeedService.SeedAsync(dbContext, logger);
        await GalleriesSeedService.SeedAsync(dbContext, logger);
        await ReviewsSeedService.SeedAsync(dbContext, logger);
        await SubscriptionsSeedService.SeedAsync(dbContext, logger);
        await NotificationsSeedService.SeedAsync(dbContext, logger);
        await AdministrationSeedService.SeedAsync(dbContext, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to initialize or seed the database.");
    }
}

// 11. Middleware Pipeline
app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

var swaggerEnabled = app.Environment.IsDevelopment()
    || app.Environment.IsEnvironment("Testing")
    || string.Equals(builder.Configuration["ENABLE_SWAGGER"], "true", StringComparison.OrdinalIgnoreCase);

if (swaggerEnabled)
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Lensora API v1");
        options.RoutePrefix = "swagger";
        options.DocumentTitle = "Lensora API — Swagger UI";
        options.DisplayRequestDuration();
        options.EnableDeepLinking();
    });
}

// 12. Health Checks
app.MapHealthChecks("/health", new HealthCheckOptions
{
    Predicate = _ => true
});

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

// 13. Wolverine HTTP Vertical Slice Endpoints & SignalR Realtime Hub
app.MapWolverineEndpoints(opts =>
{
    // Custom conventions
});
app.MapHub<LensoraRealtimeHub>("/hubs/realtime");

// 14. Frontend Compatibility Endpoints (/api/state, /api/role, /api/status, etc.)
app.MapDemoStateEndpoints();

// 15. Launch Swagger UI automatically in Development when running interactively
if (app.Environment.IsDevelopment()
    && !string.Equals(Environment.GetEnvironmentVariable("LENSORA_OPEN_SWAGGER"), "false", StringComparison.OrdinalIgnoreCase)
    && !string.Equals(Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER"), "true", StringComparison.OrdinalIgnoreCase)
    && !string.Equals(Environment.GetEnvironmentVariable("CI"), "true", StringComparison.OrdinalIgnoreCase))
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        try
        {
            var server = app.Services.GetService<IServer>();
            var addresses = server?.Features.Get<IServerAddressesFeature>()?.Addresses;
            var baseUrl = addresses?.FirstOrDefault() ?? "http://127.0.0.1:3001";
            var swaggerUrl = $"{baseUrl.TrimEnd('/')}/swagger";
            var logger = app.Services.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("Swagger UI ready at {SwaggerUrl}", swaggerUrl);

            Process.Start(new ProcessStartInfo
            {
                FileName = swaggerUrl,
                UseShellExecute = true
            });
        }
        catch
        {
            // Ignore browser launch failures in headless terminals
        }
    });
}

app.Run();

static async Task EnsureSqliteColumnAsync(LensoraDbContext dbContext, string tableName, string columnName, string columnDefinition)
{
    var connection = dbContext.Database.GetDbConnection();
    if (connection.State != System.Data.ConnectionState.Open)
    {
        await connection.OpenAsync();
    }

    await using var checkCmd = connection.CreateCommand();
    checkCmd.CommandText = $"PRAGMA table_info(\"{tableName}\");";
    var exists = false;
    await using (var reader = await checkCmd.ExecuteReaderAsync())
    {
        while (await reader.ReadAsync())
        {
            if (string.Equals(reader["name"]?.ToString(), columnName, StringComparison.OrdinalIgnoreCase))
            {
                exists = true;
                break;
            }
        }
    }

    if (!exists)
    {
        await using var alterCmd = connection.CreateCommand();
        alterCmd.CommandText = $"ALTER TABLE \"{tableName}\" ADD COLUMN \"{columnName}\" {columnDefinition};";
        await alterCmd.ExecuteNonQueryAsync();
    }
}

// Partial class declaration for WebApplicationFactory integration testing
public partial class Program { }
