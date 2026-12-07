namespace MedRepTracking.Infrastructure.Services.Storage;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Options;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;

/// <summary>
/// Stores uploaded files under the web root. Paths are always re-derived from a trusted
/// configured root so caller-supplied names can never escape it.
/// </summary>
public sealed class LocalFileStorage : IFileStorage
{
    private const string FileNameSegment = "fileName";
    private const string FolderNameSegment = "folderName";

    private static readonly StringComparison PathComparison =
        OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    private readonly string _rootFullPath;
    private readonly string _publicRoot;

    public LocalFileStorage(IWebHostEnvironment environment, IOptions<StorageOptions> options)
    {
        ArgumentNullException.ThrowIfNull(environment);
        ArgumentNullException.ThrowIfNull(options);

        _rootFullPath = ResolveRootFullPath(environment, options.Value);
        _publicRoot = ResolvePublicRoot(options.Value);
    }

    public async Task<string> UploadAsync(
        Stream content,
        string fileName,
        string folderName,
        string? contentType = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        var targetPath = ResolveUploadPath(fileName, folderName);
        var directory = Path.GetDirectoryName(targetPath);
        if (directory is null)
        {
            throw new InvalidOperationException("Resolved upload path has no directory.");
        }

        Directory.CreateDirectory(directory);

        await using (var fileStream = new FileStream(
                         targetPath,
                         FileMode.CreateNew,
                         FileAccess.Write,
                         FileShare.None,
                         bufferSize: 81920,
                         useAsync: true))
        {
            await content.CopyToAsync(fileStream, cancellationToken);
        }

        var relativePath = Path.GetRelativePath(_rootFullPath, targetPath)
            .Replace('\\', '/')
            .Trim('/');
        return "/" + _publicRoot + "/" + relativePath;
    }

    public Task<Stream?> GetAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var targetPath = ResolveIdentifierPath(filePath);
        if (!File.Exists(targetPath))
        {
            return Task.FromResult<Stream?>(null);
        }

        return Task.FromResult<Stream?>(new FileStream(
            targetPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true));
    }

    public async Task DeleteAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var targetPath = ResolveIdentifierPath(filePath);
        if (!File.Exists(targetPath))
        {
            return;
        }

        // File.Delete is a synchronous OS call; offload it rather than blocking the request thread.
        await Task.Run(() => File.Delete(targetPath), cancellationToken);
    }

    public Task<string> GetPublicUrlAsync(string filePath)
    {
        var relativePath = StripPublicRoot(filePath);
        return Task.FromResult("/" + _publicRoot + "/" + relativePath);
    }

    private string ResolveUploadPath(string fileName, string folderName)
    {
        EnsureSafeSegments(folderName, FolderNameSegment, allowSeparators: true);
        EnsureSafeSegments(fileName, FileNameSegment, allowSeparators: false);
        return CombineUnderRoot(folderName, fileName);
    }

    private string ResolveIdentifierPath(string filePath)
    {
        var relativePath = StripPublicRoot(filePath);
        return CombineUnderRoot(relativePath);
    }

    private string CombineUnderRoot(params string[] segments)
    {
        var parts = segments
            .SelectMany(segment => segment.Split('/', StringSplitOptions.RemoveEmptyEntries))
            .Select(segment => segment.Replace('\\', Path.DirectorySeparatorChar))
            .ToArray();

        var target = Path.GetFullPath(Path.Combine(_rootFullPath, Path.Combine(parts)));
        var rootPrefix = _rootFullPath.EndsWith(Path.DirectorySeparatorChar)
            ? _rootFullPath
            : _rootFullPath + Path.DirectorySeparatorChar;

        if (!target.StartsWith(rootPrefix, PathComparison))
        {
            throw new ArgumentException("Resolved path is outside the configured storage root.", "path");
        }

        return target;
    }

    private string StripPublicRoot(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || IsForbiddenAbsolutePath(filePath))
        {
            throw new ArgumentException("Storage identifier must be an application-relative path.", nameof(filePath));
        }

        var normalized = filePath.Replace('\\', '/').TrimStart('/');
        var segments = normalized.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length == 0 || segments.Any(segment => segment == ".." || segment == "."))
        {
            throw new ArgumentException("Storage identifier contains an unsafe path segment.", nameof(filePath));
        }

        var publicPrefix = _publicRoot + "/";
        if (normalized.StartsWith(publicPrefix, StringComparison.OrdinalIgnoreCase))
        {
            normalized = normalized[publicPrefix.Length..];
        }

        var remaining = normalized.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (remaining.Length == 0 || remaining.Any(segment => segment == ".." || segment == "."))
        {
            throw new ArgumentException("Storage identifier contains no file path.", nameof(filePath));
        }

        return string.Join('/', remaining);
    }

    private static bool IsForbiddenAbsolutePath(string value)
    {
        // A single leading '/' is a web-relative identifier, not a physical root on Windows.
        if (value.StartsWith("\\\\", StringComparison.Ordinal) || value.StartsWith("//", StringComparison.Ordinal))
        {
            return true;
        }

        if (Uri.TryCreate(value, UriKind.Absolute, out _))
        {
            return true;
        }

        return Path.IsPathRooted(value) && value[0] != '/';
    }

    private static void EnsureSafeSegments(string value, string parameterName, bool allowSeparators)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Path segment must not be empty.", parameterName);
        }

        var normalized = value.Replace('\\', '/');
        if (Path.IsPathRooted(value) || (!allowSeparators && normalized.Contains('/')))
        {
            throw new ArgumentException("Path segment must be relative.", parameterName);
        }

        var segments = normalized.Split('/', StringSplitOptions.None);
        if (segments.Any(segment => segment is ".." or "." || segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0))
        {
            throw new ArgumentException("Path segment contains an unsafe segment.", parameterName);
        }
    }

    private static string ResolveRootFullPath(IWebHostEnvironment environment, StorageOptions options)
    {
        var webRoot = environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
        {
            webRoot = Path.Combine(environment.ContentRootPath, "wwwroot");
        }

        var configured = string.IsNullOrWhiteSpace(options.ProfileImagesRoot)
            ? StorageOptions.DefaultProfileImagesRoot
            : options.ProfileImagesRoot.Replace('\\', '/');

        return Path.GetFullPath(Path.IsPathRooted(configured) ? configured : Path.Combine(webRoot, configured));
    }

    private static string ResolvePublicRoot(StorageOptions options)
    {
        // A rooted path is a physical override (e.g. tests); public URLs stay stable.
        if (string.IsNullOrWhiteSpace(options.ProfileImagesRoot) || Path.IsPathRooted(options.ProfileImagesRoot))
        {
            return StorageOptions.DefaultProfileImagesRoot;
        }

        return options.ProfileImagesRoot
            .Replace('\\', '/')
            .Trim('/')
            .Trim();
    }
}
