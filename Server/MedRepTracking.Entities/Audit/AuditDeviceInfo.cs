namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Device details derived from a User-Agent by a replaceable parser. Everything is optional;
/// an unknown User-Agent must never prevent event creation.
/// </summary>
public sealed record AuditDeviceInfo(
    string? DeviceType,
    string? OperatingSystem,
    string? Browser,
    string? BrowserVersion);
