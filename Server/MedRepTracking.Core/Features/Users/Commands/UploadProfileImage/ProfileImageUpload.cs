namespace MedRepTracking.Core.Features.Users.Commands.UploadProfileImage;

/// <summary>
/// Stream and metadata for a profile image upload. Deliberately free of ASP.NET Core types
/// so the application layer stays independent of the HTTP presentation layer.
/// </summary>
public sealed record ProfileImageUpload(
    string? FileName,
    string? ContentType,
    long Length,
    Stream? Content)
{
    /// <summary>Placeholder for a missing file, allowing validation to produce a 422 response.</summary>
    public static ProfileImageUpload Empty { get; } = new(null, null, 0, Stream.Null);
}
