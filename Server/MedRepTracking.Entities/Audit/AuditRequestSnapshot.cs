namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Immutable snapshot of server-resolved request metadata. IP and timestamp come from the
/// HTTP connection and server clock; a client cannot populate any of these fields directly.
/// </summary>
public sealed record AuditRequestSnapshot(
    string? ClientIp,
    string? UserAgent,
    Guid CorrelationId,
    DateTimeOffset RequestTimestampUtc,
    string? SessionId,
    AuditDeviceInfo? Device,
    AuditLocationMetadata? Location);
