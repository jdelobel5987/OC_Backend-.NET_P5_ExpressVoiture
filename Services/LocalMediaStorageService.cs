using ExpressVoiture.Interfaces;

namespace ExpressVoiture.Services;

public class LocalMediaStorageService(
    IWebHostEnvironment environment) : IMediaStorageService
{
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    private static readonly HashSet<string> AllowedExtensions =
    [
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    ];

    private static readonly HashSet<string> AllowedContentTypes =
    [
        "image/jpeg",
        "image/png",
        "image/webp"
    ];

    public async Task<string> SaveAsync(IFormFile file, int vehicleId)
    {
        if (file.Length <= 0)
            throw new InvalidDataException("Le fichier est vide.");

        if (file.Length > MaxFileSize)
            throw new InvalidDataException("Le fichier est trop volumineux (max 5 Mo).");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        var contentType = file.ContentType.ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension) || !AllowedContentTypes.Contains(contentType))
            throw new InvalidDataException("Le type de fichier n'est pas autorisé (autorisé : .jpg, .jpeg, .png, .webp).");

        var webRootPath = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");

        var relativeDirectory = Path.Combine("uploads", "vehicles", vehicleId.ToString());

        var physicalDirectory = Path.Combine(webRootPath, relativeDirectory);

        Directory.CreateDirectory(physicalDirectory);

        var storedFileName = $"{Guid.NewGuid():N}{extension}";

        var physicalPath = Path.Combine(physicalDirectory, storedFileName);

        await using var stream = new FileStream(physicalPath, FileMode.CreateNew);

        await file.CopyToAsync(stream);

        var relativePath = Path.Combine(relativeDirectory, storedFileName)
                               .Replace(Path.DirectorySeparatorChar, '/');

        return $"/{relativePath}";
    }

    public Task DeleteAsync(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return Task.CompletedTask;

        var webRootPath = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");

        var relativePath = url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);

        var rootPath = Path.GetFullPath(webRootPath);

        var physicalPath = Path.GetFullPath(
            Path.Combine(rootPath, relativePath));

        if (!physicalPath.StartsWith(rootPath, StringComparison.OrdinalIgnoreCase))
            return Task.CompletedTask;

        if (File.Exists(physicalPath))
            File.Delete(physicalPath);

        return Task.CompletedTask;
    }
}
