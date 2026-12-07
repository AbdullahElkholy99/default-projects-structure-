namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Optional, future-facing geolocation metadata. No provider is called in Phase A and every
/// field stays null until a trusted provider is introduced in a later phase.
/// </summary>
public sealed record AuditLocationMetadata(
    string? CountryCode,
    string? Region,
    string? City,
    double? Latitude,
    double? Longitude)
{
    /// <summary>Location unavailable — the Phase A default.</summary>
    public static AuditLocationMetadata None => new(null, null, null, null, null);
}
