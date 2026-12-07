namespace MedRepTracking.Core.Options;

public sealed class LocalizationOptions
{
    public string[] SupportedCultures { get; set; } = new[] { "en-US", "ar-EG" };

    public string DefaultCulture { get; set; } = "en-US";
}