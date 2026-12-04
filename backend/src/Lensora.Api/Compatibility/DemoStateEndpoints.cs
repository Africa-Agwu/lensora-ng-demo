using System.Text.Json;
using System.Text.Json.Nodes;
using Lensora.Api.Compatibility;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Lensora.Api.Compatibility;

public static class DemoStateEndpoints
{
    public static IEndpointRouteBuilder MapDemoStateEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/state", (HttpContext context, DemoStateService stateService) =>
        {
            var token = context.Request.Cookies["lensora_session"];
            var state = stateService.GetOrCreateSession(token, out var activeToken, out var isNew);
            if (isNew || string.IsNullOrWhiteSpace(token))
            {
                AppendCookie(context, activeToken);
            }

            return Results.Content(state.ToJsonString(), "application/json");
        });

        app.MapPost("/api/role", async (HttpContext context, DemoStateService stateService) =>
        {
            var token = GetOrCreateToken(context, stateService, out _);
            using var doc = await JsonDocument.ParseAsync(context.Request.Body);
            var root = doc.RootElement;
            var role = root.TryGetProperty("role", out var rProp) ? rProp.GetString() ?? "client" : "client";
            var creativeId = root.TryGetProperty("creativeId", out var cProp) ? cProp.GetString() : null;

            var (success, error, statusCode) = stateService.SwitchRole(token, role, creativeId, out var state);
            if (!success)
            {
                return Results.Json(new { error }, statusCode: statusCode);
            }

            return Results.Content(JsonSerializer.Serialize(new { result = (object?)null, state }), "application/json");
        });

        app.MapPost("/api/status", async (HttpContext context, DemoStateService stateService) =>
        {
            var token = GetOrCreateToken(context, stateService, out _);
            using var doc = await JsonDocument.ParseAsync(context.Request.Body);
            var root = doc.RootElement;
            var bookingId = root.TryGetProperty("bookingId", out var bProp) ? bProp.GetString() ?? "" : "";
            var status = root.TryGetProperty("status", out var sProp) ? sProp.GetString() ?? "" : "";

            var (success, error, statusCode) = stateService.UpdateStatus(token, bookingId, status, out var state);
            if (!success)
            {
                return Results.Json(new { error }, statusCode: statusCode);
            }

            return Results.Content(JsonSerializer.Serialize(new { result = (object?)null, state }), "application/json");
        });

        app.MapPost("/api/profile", async (HttpContext context, DemoStateService stateService) =>
        {
            var token = GetOrCreateToken(context, stateService, out _);
            using var doc = await JsonDocument.ParseAsync(context.Request.Body);
            var root = doc.RootElement;
            var creativeId = root.TryGetProperty("creativeId", out var cProp) ? cProp.GetString() ?? "" : "";
            if (!root.TryGetProperty("acceptingBookings", out var aProp) || (aProp.ValueKind != JsonValueKind.True && aProp.ValueKind != JsonValueKind.False))
            {
                return Results.Json(new { error = "Invalid availability" }, statusCode: 400);
            }
            var acceptingBookings = aProp.GetBoolean();

            var (success, error, statusCode) = stateService.UpdateProfile(token, creativeId, acceptingBookings, out var state);
            if (!success)
            {
                return Results.Json(new { error }, statusCode: statusCode);
            }

            return Results.Content(JsonSerializer.Serialize(new { result = (object?)null, state }), "application/json");
        });

        app.MapPost("/api/favorite", async (HttpContext context, DemoStateService stateService) =>
        {
            var token = GetOrCreateToken(context, stateService, out _);
            using var doc = await JsonDocument.ParseAsync(context.Request.Body);
            var root = doc.RootElement;
            var bookingId = root.TryGetProperty("bookingId", out var bProp) ? bProp.GetString() ?? "" : "";
            var photoId = root.TryGetProperty("photoId", out var pProp) ? pProp.GetString() ?? "" : "";

            var (success, error, statusCode) = stateService.ToggleFavorite(token, bookingId, photoId, out var state);
            if (!success)
            {
                return Results.Json(new { error }, statusCode: statusCode);
            }

            return Results.Content(JsonSerializer.Serialize(new { result = (object?)null, state }), "application/json");
        });

        app.MapPost("/api/review", async (HttpContext context, DemoStateService stateService) =>
        {
            var token = GetOrCreateToken(context, stateService, out _);
            using var doc = await JsonDocument.ParseAsync(context.Request.Body);
            var root = doc.RootElement;
            var bookingId = root.TryGetProperty("bookingId", out var bProp) ? bProp.GetString() ?? "" : "";
            var rating = root.TryGetProperty("rating", out var rProp) && rProp.TryGetInt32(out var rVal) ? rVal : 0;
            var comment = root.TryGetProperty("comment", out var cProp) ? cProp.GetString() ?? "" : "";

            var (success, error, statusCode) = stateService.SubmitReview(token, bookingId, rating, comment, out var state);
            if (!success)
            {
                return Results.Json(new { error }, statusCode: statusCode);
            }

            return Results.Content(JsonSerializer.Serialize(new { result = (object?)null, state }), "application/json");
        });

        app.MapPost("/api/reset", (HttpContext context, DemoStateService stateService) =>
        {
            var token = GetOrCreateToken(context, stateService, out _);
            var state = stateService.Reset(token);
            return Results.Content(JsonSerializer.Serialize(new { result = (object?)null, state }), "application/json");
        });

        return app;
    }

    private static string GetOrCreateToken(HttpContext context, DemoStateService stateService, out JsonNode state)
    {
        var token = context.Request.Cookies["lensora_session"];
        state = stateService.GetOrCreateSession(token, out var activeToken, out var isNew);
        if (isNew || string.IsNullOrWhiteSpace(token))
        {
            AppendCookie(context, activeToken);
        }
        return activeToken;
    }

    private static void AppendCookie(HttpContext context, string token)
    {
        context.Response.Cookies.Append("lensora_session", token, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            MaxAge = TimeSpan.FromDays(7)
        });
    }
}
