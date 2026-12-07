namespace MedRepTracking.Core.Abstractions.Audit;

using MedRepTracking.Entities.Audit;

/// <summary>Deterministically serializes versioned audit payloads after central redaction.</summary>
public interface IAuditPayloadSerializer
{
    /// <summary>Returns deterministic, redacted JSON for the supplied payload.</summary>
    string Serialize(IAuditEventPayload payload);
}
