using Lensora.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Wolverine.Http;

namespace Lensora.Modules.Studios.Features.Portfolio;

public record MediaUploadResponse(string Url, string MediaType, string FileName, long SizeBytes);

public static class MediaUploadEndpoints
{
    private static readonly Dictionary<string, (string ContentType, string MediaType)> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = ("image/jpeg", "image"),
            [".jpeg"] = ("image/jpeg", "image"),
            [".png"] = ("image/png", "image"),
            [".webp"] = ("image/webp", "image"),
            [".mp4"] = ("video/mp4", "video"),
            [".webm"] = ("video/webm", "video"),
            [".mov"] = ("video/quicktime", "video")
        };

    private static string ResolveMediaRoot(IConfiguration configuration)
    {
        var configured = configuration["LENSORA_MEDIA_ROOT"];
        return string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(AppContext.BaseDirectory, "uploads")
            : configured;
    }

    [WolverinePost("/api/studios/{studioId:guid}/media/upload")]
    public static async Task<IResult> Upload(
        Guid studioId,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var authError = await ManagePortfolioEndpoints.EnsureCanManageStudioAsync(
            studioId, httpContext, dbContext, cancellationToken);
        if (authError is not null) return authError;

        if (!httpContext.Request.HasFormContentType)
        {
            return Results.BadRequest(new { message = "Multipart form data is required." });
        }

        var form = await httpContext.Request.ReadFormAsync(cancellationToken);
        var file = form.Files.GetFile("file") ?? form.Files.FirstOrDefault();
        if (file is null || file.Length == 0)
        {
            return Results.BadRequest(new { message = "Please choose an image or video file to upload." });
        }

        const long maxBytes = 100L * 1024 * 1024; // 100 MB
        if (file.Length > maxBytes)
        {
            return Results.BadRequest(new { message = "File exceeds the 100 MB upload limit." });
        }

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(ext) || !AllowedExtensions.TryGetValue(ext, out var meta))
        {
            return Results.BadRequest(new
            {
                message = "Unsupported file format. Allowed: JPG, PNG, WEBP, MP4, WEBM, MOV."
            });
        }

        var safeFileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var studioDir = Path.Combine(ResolveMediaRoot(configuration), "studios", studioId.ToString("N"));
        Directory.CreateDirectory(studioDir);

        var filePath = Path.Combine(studioDir, safeFileName);
        await using (var stream = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        var publicUrl = $"/api/media/files/{studioId:D}/{safeFileName}";
        return Results.Ok(new MediaUploadResponse(publicUrl, meta.MediaType, safeFileName, file.Length));
    }

    [WolverineGet("/api/media/files/{studioId:guid}/{fileName}")]
    public static IResult Serve(
        Guid studioId,
        string fileName,
        IConfiguration configuration)
    {
        var safeName = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(safeName) || safeName != fileName)
        {
            return Results.BadRequest();
        }

        var ext = Path.GetExtension(safeName);
        if (!AllowedExtensions.TryGetValue(ext, out var meta))
        {
            return Results.NotFound();
        }

        var filePath = Path.Combine(ResolveMediaRoot(configuration), "studios", studioId.ToString("N"), safeName);
        if (!File.Exists(filePath))
        {
            return Results.NotFound();
        }

        return Results.File(filePath, contentType: meta.ContentType, enableRangeProcessing: true);
    }
}
