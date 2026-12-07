namespace MedRepTracking.Core.Options;

/// <summary>
/// Global kill switch for external authentication. It is intentionally opt-in:
/// missing configuration leaves external authentication disabled.
/// </summary>
public sealed class ExternalAuthFeatureOptions
{
    public const string SectionName = "Authentication";

    public bool ExternalProvidersEnabled { get; set; }
}
