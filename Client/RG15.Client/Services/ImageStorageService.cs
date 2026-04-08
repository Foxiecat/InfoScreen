using Microsoft.AspNetCore.Components.Forms;

namespace RG15.Client.Services;

public partial class ImageStorageService(
    IWebHostEnvironment environment,
    ILogger<ImageStorageService> logger)
{
    public async Task<string> SaveImageAsync(IBrowserFile file, string subfolder)
    {
        string folder = Path.Combine(environment.WebRootPath, "images", subfolder);
        Directory.CreateDirectory(folder);

        string fileName = $"{file.Name}";
        string fullPath = Path.Combine(folder, fileName);
        string relativePath = $"images/{subfolder}/{fileName}";

        await using FileStream stream = new(fullPath, FileMode.Create);
        await file.OpenReadStream(maxAllowedSize: 5 * 1024 * 1024).CopyToAsync(stream);

        LogImageSavedPath(logger, relativePath);
        return relativePath;
    }

    public void RemoveImageAsync(string path)
    {
        string fullPath = Path.Combine(environment.WebRootPath, path);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    [LoggerMessage(LogLevel.Information, "Image saved. Path: {Path}")]
    static partial void LogImageSavedPath(ILogger<ImageStorageService> logger, string Path);
}