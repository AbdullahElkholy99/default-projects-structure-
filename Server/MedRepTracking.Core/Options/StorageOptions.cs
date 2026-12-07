namespace MedRepTracking.Core.Options;

/// <summary>
/// Storage settings shared by the application and infrastructure layers.
/// Bound from configuration section <c>Storage</c>.
/// </summary>
public sealed class StorageOptions
{
    /// <summary>Default web-relative root used for profile image uploads.</summary>
    public const string DefaultProfileImagesRoot = "Uploads/profile-images";

    /// <summary>
    /// Root folder for profile images, relative to the web root by default.
    /// An absolute path may be supplied by tests or dedicated deployments; public URLs
    /// always use the web-relative default root so clients see a stable path.
    /// </summary>
    public string ProfileImagesRoot { get; set; } = DefaultProfileImagesRoot;
}
