using Microsoft.AspNetCore.Components.Forms;
using System.Text.RegularExpressions;

namespace InfoScreen.Client.Services;

public partial class ImageStorageService(
    IWebHostEnvironment environment,
    ILogger<ImageStorageService> logger)
{
    private static readonly Regex ValidFolderPattern = new("^[a-zA-Z0-9_-]+$", RegexOptions.Compiled);

    public async Task<string> SaveImageAsync(IBrowserFile file, string subfolder)
    {
        string safeSubfolder = GetSafeSubfolder(subfolder);
        string folder = Path.Combine(environment.WebRootPath, "images", safeSubfolder);
        Directory.CreateDirectory(folder);

        string extension = Path.GetExtension(file.Name);
        string fileName = $"{Guid.NewGuid():N}{extension}";
        string fullPath = Path.Combine(folder, fileName);
        string relativePath = $"images/{safeSubfolder}/{fileName}";

        await using FileStream stream = new(fullPath, FileMode.Create);
        await file.OpenReadStream(maxAllowedSize: 5 * 1024 * 1024).CopyToAsync(stream);

        LogImageSavedPath(logger, relativePath);
        return relativePath;
    }

    public void RemoveImageAsync(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        string normalized = path.Replace('\\', '/').TrimStart('/');
        if (!normalized.StartsWith("images/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        string fullPath = Path.Combine(environment.WebRootPath, normalized);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    private static string GetSafeSubfolder(string subfolder)
    {
        string normalized = subfolder.Trim();
        if (!ValidFolderPattern.IsMatch(normalized))
        {
            throw new ArgumentException("Subfolder contains invalid characters.", nameof(subfolder));
        }

        return normalized;
    }

    [LoggerMessage(LogLevel.Information, "Image saved. Path: {Path}")]
    static partial void LogImageSavedPath(ILogger<ImageStorageService> logger, string Path);
}
