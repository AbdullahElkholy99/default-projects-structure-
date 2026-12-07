namespace MedRepTracking.Entities.Audit;

/// <summary>Base record for versioned, event-specific audit payloads.</summary>
public abstract record AuditEventPayload : IAuditEventPayload
{
    /// <inheritdoc />
    public int SchemaVersion { get; init; } = 1;
}
