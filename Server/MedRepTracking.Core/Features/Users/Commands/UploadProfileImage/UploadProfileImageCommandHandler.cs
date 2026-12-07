namespace MedRepTracking.Core.Features.Users.Commands.UploadProfileImage;

using System.Globalization;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Features.Users.Responses;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

public sealed class UploadProfileImageCommandHandler : IRequestHandler<UploadProfileImageCommand, Result<ProfileImageResponse>>
{
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;
    private readonly IFileStorage _storage;
    private readonly IStringLocalizer<SharedResources> _localizer;
    private readonly ILogger<UploadProfileImageCommandHandler> _logger;

    public UploadProfileImageCommandHandler(
        IUserRepository users,
        ICurrentUser currentUser,
        IFileStorage storage,
        IStringLocalizer<SharedResources> localizer,
        ILogger<UploadProfileImageCommandHandler> logger)
    {
        _users = users;
        _currentUser = currentUser;
        _storage = storage;
        _localizer = localizer;
        _logger = logger;
    }

    public async Task<Result<ProfileImageResponse>> Handle(
        UploadProfileImageCommand command,
        CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<ProfileImageResponse>(Error.NotFound(
                "UserIsNotFound",
                _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        var upload = command.File ?? ProfileImageUpload.Empty;
        var previousImage = user.ProfileImageUrl;
        var folderName = DateTime.UtcNow.ToString("yyyy/MM", CultureInfo.InvariantCulture);

        string storedPath;
        try
        {
            await using var validatedContent = await ReadAndValidateImageContentAsync(upload, cancellationToken);
            if (validatedContent is null)
            {
                return Result.Failure<ProfileImageResponse>(Error.Validation(
                    "InvalidImageContent",
                    _localizer[SharedResourcesKeys.FailedToUploadImage]));
            }

            var fileName = Guid.NewGuid().ToString("N") + validatedContent.Extension;
            storedPath = await _storage.UploadAsync(
                validatedContent.Content,
                fileName,
                folderName,
                validatedContent.ContentType,
                cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not store a profile image for user {UserId}", userId);
            return Result.Failure<ProfileImageResponse>(Error.Failure(
                "FailedToUploadImage",
                _localizer[SharedResourcesKeys.FailedToUploadImage]));
        }

        var publicUrl = await _storage.GetPublicUrlAsync(storedPath);
        user.SetProfileImageUrl(storedPath);
        _users.Update(user);

        if (!string.IsNullOrWhiteSpace(previousImage)
            && !string.Equals(previousImage, storedPath, StringComparison.OrdinalIgnoreCase))
        {
            await TryDeleteAsync(previousImage, userId);
        }

        return Result.Success(new ProfileImageResponse(publicUrl));
    }

    private async Task TryDeleteAsync(string storedPath, Guid userId)
    {
        try
        {
            await _storage.DeleteAsync(storedPath);
        }
        catch (Exception exception)
        {
            // The replacement is already committed; a cleanup failure must not undo it.
            _logger.LogWarning(exception, "Could not delete previous profile image {Path} for user {UserId}", storedPath, userId);
        }
    }

    private static async Task<ValidatedImageContent?> ReadAndValidateImageContentAsync(
        ProfileImageUpload upload,
        CancellationToken cancellationToken)
    {
        if (upload.Content is null || upload.Length <= 0)
        {
            return null;
        }

        var source = upload.Content;
        MemoryStream? ownedCopy = null;
        Stream readable = source;

        if (!source.CanSeek)
        {
            ownedCopy = new MemoryStream();
            await source.CopyToAsync(ownedCopy, cancellationToken);
            ownedCopy.Position = 0;
            readable = ownedCopy;
        }
        else if (source.Position != 0)
        {
            source.Position = 0;
        }

        try
        {
            var header = new byte[16];
            var read = await readable.ReadAsync(header.AsMemory(0, header.Length), cancellationToken);
            if (read < 12)
            {
                ownedCopy?.Dispose();
                return null;
            }

            var detected = DetectImageType(header.AsSpan(0, read));
            if (detected is null)
            {
                ownedCopy?.Dispose();
                return null;
            }

            var declared = NormalizeContentType(upload.ContentType);
            if (declared is null || !detected.IsCompatibleWithDeclaredContentType(declared))
            {
                ownedCopy?.Dispose();
                return null;
            }

            if (readable.CanSeek)
            {
                readable.Position = 0;
            }

            return new ValidatedImageContent(readable, detected.ContentType, detected.Extension, ownedCopy);
        }
        catch
        {
            ownedCopy?.Dispose();
            throw;
        }
    }

    private static DetectedImageType? DetectImageType(ReadOnlySpan<byte> header)
    {
        if (header.Length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
        {
            return DetectedImageType.Jpeg;
        }

        if (header.Length >= 8
            && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
            && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
        {
            return DetectedImageType.Png;
        }

        if (header.Length >= 12
            && header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46
            && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50)
        {
            return DetectedImageType.WebP;
        }

        return null;
    }

    private static string? NormalizeContentType(string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
        {
            return null;
        }

        return contentType.Trim().ToLowerInvariant();
    }

    private sealed record DetectedImageType(string ContentType, string Extension, IReadOnlyCollection<string> CompatibleContentTypes)
    {
        public static readonly DetectedImageType Jpeg = new("image/jpeg", ".jpg", ["image/jpeg", "image/jpg"]);
        public static readonly DetectedImageType Png = new("image/png", ".png", ["image/png"]);
        public static readonly DetectedImageType WebP = new("image/webp", ".webp", ["image/webp"]);

        public bool IsCompatibleWithDeclaredContentType(string declaredContentType)
            => CompatibleContentTypes.Contains(declaredContentType, StringComparer.OrdinalIgnoreCase);
    }

    private sealed class ValidatedImageContent : IAsyncDisposable
    {
        public ValidatedImageContent(Stream content, string contentType, string extension, MemoryStream? ownedCopy)
        {
            Content = content;
            ContentType = contentType;
            Extension = extension;
            _ownedCopy = ownedCopy;
        }

        public Stream Content { get; }
        public string ContentType { get; }
        public string Extension { get; }

        private readonly MemoryStream? _ownedCopy;

        public ValueTask DisposeAsync()
        {
            _ownedCopy?.Dispose();
            return ValueTask.CompletedTask;
        }
    }

}
