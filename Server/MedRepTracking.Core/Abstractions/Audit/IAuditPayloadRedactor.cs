namespace MedRepTracking.Core.Abstractions.Audit;

using System.Text.Json.Nodes;

/// <summary>Central redaction policy applied to every audit payload before persistence.</summary>
public interface IAuditPayloadRedactor
{
    /// <summary>Returns a redacted copy/tree; no sensitive value may survive in the result.</summary>
    JsonNode? Redact(JsonNode? payload);
}
