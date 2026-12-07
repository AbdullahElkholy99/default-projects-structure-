namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Event-specific detail attached to an <see cref="AuditEventEnvelope"/>. Common metadata
/// never belongs in the payload; each payload version owns its own schema version.
/// </summary>
public interface IAuditEventPayload
{
    /// <summary>Version of this payload's shape, starting at 1.</summary>
    int SchemaVersion { get; }
}
