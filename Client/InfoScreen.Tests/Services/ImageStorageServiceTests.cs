using InfoScreen.Services;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;

namespace InfoScreen.Tests.Services;

public class ImageStorageServiceTests
{
    [Fact]
    public async Task SaveImageAsync_SavesImageAndReturnsRelativePath()
    {
        string webRoot = CreateTempDirectory();
        try
        {
            ImageStorageService sut = new(new StubWebHostEnvironment(webRoot), NullLogger<ImageStorageService>.Instance);
            byte[] expectedContent = [1, 2, 3, 4, 5];
            IBrowserFile file = new StubBrowserFile("logo.png", "image/png", expectedContent);

            string relativePath = await sut.SaveImageAsync(file, "logos");

            Assert.StartsWith("images/logos/", relativePath, StringComparison.Ordinal);
            Assert.EndsWith(".png", relativePath, StringComparison.OrdinalIgnoreCase);

            string fullPath = Path.Combine(webRoot, relativePath.Replace('/', Path.DirectorySeparatorChar));
            Assert.True(File.Exists(fullPath));
            byte[] actualContent = await File.ReadAllBytesAsync(fullPath);
            Assert.Equal(expectedContent, actualContent);
        }
        finally
        {
            DeleteDirectoryIfExists(webRoot);
        }
    }

    [Fact]
    public async Task SaveImageAsync_ThrowsArgumentException_WhenSubfolderContainsInvalidCharacters()
    {
        string webRoot = CreateTempDirectory();
        try
        {
            ImageStorageService sut = new(new StubWebHostEnvironment(webRoot), NullLogger<ImageStorageService>.Instance);
            IBrowserFile file = new StubBrowserFile("logo.png", "image/png", [1, 2, 3]);

            Task action() => sut.SaveImageAsync(file, "../logos");

            await Assert.ThrowsAsync<ArgumentException>(action);
        }
        finally
        {
            DeleteDirectoryIfExists(webRoot);
        }
    }

    [Fact]
    public void RemoveImageAsync_DeletesFile_WhenPathIsInsideImagesFolder()
    {
        string webRoot = CreateTempDirectory();
        try
        {
            string fullPath = Path.Combine(webRoot, "images", "maps", "map.png");
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllBytes(fullPath, [9, 8, 7]);

            ImageStorageService sut = new(new StubWebHostEnvironment(webRoot), NullLogger<ImageStorageService>.Instance);

            sut.RemoveImageAsync("images/maps/map.png");

            Assert.False(File.Exists(fullPath));
        }
        finally
        {
            DeleteDirectoryIfExists(webRoot);
        }
    }

    [Fact]
    public void RemoveImageAsync_DoesNotDeleteFile_WhenPathIsOutsideImagesFolder()
    {
        string webRoot = CreateTempDirectory();
        try
        {
            string fullPath = Path.Combine(webRoot, "documents", "notes.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, "keep me");

            ImageStorageService sut = new(new StubWebHostEnvironment(webRoot), NullLogger<ImageStorageService>.Instance);

            sut.RemoveImageAsync("documents/notes.txt");

            Assert.True(File.Exists(fullPath));
        }
        finally
        {
            DeleteDirectoryIfExists(webRoot);
        }
    }

    private static string CreateTempDirectory()
    {
        string path = Path.Combine(Path.GetTempPath(), "infoscreen-client-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private static void DeleteDirectoryIfExists(string path)
    {
        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
    }

    private sealed class StubWebHostEnvironment(string webRootPath) : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "InfoScreen.Tests";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = webRootPath;
        public string EnvironmentName { get; set; } = "Development";
        public string ContentRootPath { get; set; } = webRootPath;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    private sealed class StubBrowserFile(string name, string contentType, byte[] bytes) : IBrowserFile
    {
        private readonly byte[] _bytes = bytes;

        public DateTimeOffset LastModified { get; } = DateTimeOffset.UtcNow;
        public string Name { get; } = name;
        public long Size { get; } = bytes.LongLength;
        public string ContentType { get; } = contentType;

        public Stream OpenReadStream(long maxAllowedSize = 512000, CancellationToken cancellationToken = default)
        {
            if (Size > maxAllowedSize)
            {
                throw new IOException("File exceeds max allowed size.");
            }

            return new MemoryStream(_bytes, writable: false);
        }
    }
}
