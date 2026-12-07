namespace MedRepTracking.Core.Abstractions;

/// <summary>
/// File storage contract. The Application never sees IFormFile or the filesystem;
/// uploads arrive as streams and return a storage identifier (path or cloud public ID).
/// </summary>
public interface IFileStorage
{
    Task<string> UploadAsync(
        Stream content,
        string fileName,
        string folderName,
        string? contentType = null,
        CancellationToken cancellationToken = default);

    Task<Stream?> GetAsync(string filePath, CancellationToken cancellationToken = default);

    Task DeleteAsync(string filePath, CancellationToken cancellationToken = default);

    Task<string> GetPublicUrlAsync(string filePath);
}