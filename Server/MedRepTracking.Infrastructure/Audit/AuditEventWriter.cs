namespace MedRepTracking.Infrastructure.Audit;

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Entities.Audit;

/// <summary>
/// Stages a versioned audit envelope as an <see cref="AuditLogEntry"/> through the existing
/// scoped repository. This writer never saves, commits, queues, publishes or opens a
/// transaction: the caller's <c>TransactionBehavior</c>/<c>UnitOfWork</c> own the transaction.
/// </summary>
public sealed class AuditEventWriter : IAuditEventWriter
{
    private const int MaxActionLength = 100;
    private const int MaxResourceLength = 100;
    private const int MaxIpAddressLength = 64;
    private const int MaxDetailsLength = 1000;

    private static readonly JsonSerializerOptions DetailsOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false,
    };

    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IAuditPayloadSerializer _payloadSerializer;

    public AuditEventWriter(
        IAuditLogRepository auditLogRepository,
        IAuditPayloadSerializer payloadSerializer)
    {
        _auditLogRepository = auditLogRepository;
        _payloadSerializer = payloadSerializer;
    }

    /// <inheritdoc />
    public async Task WriteAsync(AuditEventEnvelope auditEvent, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(auditEvent);

        Validate(auditEvent);

        var serializedPayload = _payloadSerializer.Serialize(auditEvent.Payload);
        var details = BuildDetails(auditEvent, serializedPayload);

        var entry = AuditLogEntry.CreateForEvent(
            auditEvent.EventId,
            auditEvent.ActorUserId,
            ResolveTargetUserId(auditEvent),
            auditEvent.EventType.Value,
            auditEvent.EntityType,
            details,
            auditEvent.OccurredAtUtc,
            auditEvent.Request?.ClientIp);

        await _auditLogRepository.AddAsync(entry, cancellationToken);
    }

    private static void Validate(AuditEventEnvelope auditEvent)
    {
        if (!auditEvent.EventType.IsDefined || !AuditEventTypes.IsDefined(auditEvent.EventType))
        {
            throw new ArgumentException("The event type must come from the central audit taxonomy.", nameof(auditEvent));
        }

        if (auditEvent.EventId == Guid.Empty)
        {
            throw new ArgumentException("An audit event id is required.", nameof(auditEvent));
        }

        if (auditEvent.CorrelationId == Guid.Empty)
        {
            throw new ArgumentException("An audit correlation id is required.", nameof(auditEvent));
        }

        if (auditEvent.OccurredAtUtc.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("The audit event timestamp must be UTC.", nameof(auditEvent));
        }

        if (auditEvent.Payload.SchemaVersion < 1)
        {
            throw new ArgumentException("The audit payload schema version must be at least 1.", nameof(auditEvent));
        }

        if (auditEvent.EventType.Value.Length > MaxActionLength)
        {
            throw new ArgumentException(
                $"Audit event type cannot exceed {MaxActionLength} characters.",
                nameof(auditEvent));
        }

        if (auditEvent.EntityType?.Length > MaxResourceLength)
        {
            throw new ArgumentException(
                $"Audit entity type cannot exceed {MaxResourceLength} characters.",
                nameof(auditEvent));
        }

        if (auditEvent.Request?.ClientIp?.Length > MaxIpAddressLength)
        {
            throw new ArgumentException(
                $"Audit client IP cannot exceed {MaxIpAddressLength} characters.",
                nameof(auditEvent));
        }
    }

    /// <summary>
    /// The existing entity has a dedicated target-user column. Only a User entity id is mapped
    /// there; other entity types remain in the entity fields inside Details. No inference from
    /// arbitrary payload JSON is performed.
    /// </summary>
    private static Guid? ResolveTargetUserId(AuditEventEnvelope auditEvent) =>
        string.Equals(auditEvent.EntityType, "User", StringComparison.OrdinalIgnoreCase)
        && Guid.TryParse(auditEvent.EntityId, out var targetUserId)
            ? targetUserId
            : null;

    private string BuildDetails(AuditEventEnvelope auditEvent, string serializedPayload)
    {
        var payloadNode = JsonNode.Parse(serializedPayload)
            ?? throw new InvalidOperationException("The serialized audit payload was empty.");

        var details = new JsonObject
        {
            ["eventId"] = auditEvent.EventId,
            ["eventType"] = auditEvent.EventType.Value,
            ["category"] = auditEvent.Category.ToString(),
            ["actorType"] = auditEvent.ActorType.ToString(),
            ["entityType"] = auditEvent.EntityType,
            ["entityId"] = auditEvent.EntityId,
            ["sessionId"] = auditEvent.SessionId,
            ["correlationId"] = auditEvent.CorrelationId,
            ["envelopeSchemaVersion"] = auditEvent.SchemaVersion,
            ["payloadSchemaVersion"] = auditEvent.Payload.SchemaVersion,
            ["payload"] = payloadNode,
        };

        if (auditEvent.Request is { } request)
        {
            var requestNode = new JsonObject
            {
                ["clientIp"] = request.ClientIp,
                ["userAgent"] = request.UserAgent,
                ["correlationId"] = request.CorrelationId,
                ["requestTimestampUtc"] = request.RequestTimestampUtc,
            };

            if (request.Device is { } device)
            {
                requestNode["device"] = new JsonObject
                {
                    ["deviceType"] = device.DeviceType,
                    ["operatingSystem"] = device.OperatingSystem,
                    ["browser"] = device.Browser,
                    ["browserVersion"] = device.BrowserVersion,
                };
            }

            if (request.Location is { } location)
            {
                requestNode["location"] = new JsonObject
                {
                    ["countryCode"] = location.CountryCode,
                    ["region"] = location.Region,
                    ["city"] = location.City,
                    ["latitude"] = location.Latitude,
                    ["longitude"] = location.Longitude,
                };
            }

            details["request"] = requestNode;
        }

        var json = details.ToJsonString(DetailsOptions);
        if (json.Length > MaxDetailsLength)
        {
            throw new InvalidOperationException(
                $"Audit event '{auditEvent.EventType}' details exceed the existing AuditLogEntries.Details column " +
                $"({json.Length} > {MaxDetailsLength}). Widen the column in a reviewed migration or reduce the event payload.");
        }

        return json;
    }
}
