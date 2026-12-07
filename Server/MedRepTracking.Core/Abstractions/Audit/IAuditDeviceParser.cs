namespace MedRepTracking.Core.Abstractions.Audit;

using MedRepTracking.Entities.Audit;

/// <summary>Small replaceable parser for User-Agent device hints. No external dependency.</summary>
public interface IAuditDeviceParser
{
    /// <summary>Parses best-effort device information from a User-Agent string.</summary>
    AuditDeviceInfo Parse(string? userAgent);
}
