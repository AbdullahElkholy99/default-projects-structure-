namespace MedRepTracking.Core.Services.Audit;

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Entities.Audit;

/// <summary>
/// Deterministic JSON serializer for versioned audit payloads. Serialization uses the runtime
/// payload type and always passes the result through the central redaction policy.
/// </summary>
public sealed class AuditPayloadSerializer : IAuditPayloadSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false,
    };

    private readonly IAuditPayloadRedactor _redactor;

    public AuditPayloadSerializer(IAuditPayloadRedactor redactor) => _redactor = redactor;

    /// <inheritdoc />
    public string Serialize(IAuditEventPayload payload)
    {
        ArgumentNullException.ThrowIfNull(payload);

        var json = JsonSerializer.Serialize(payload, payload.GetType(), Options);
        var node = JsonNode.Parse(json);
        var redacted = _redactor.Redact(node);

        return redacted?.ToJsonString(Options) ?? "{}";
    }
}
