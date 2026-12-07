namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Immutable, versioned audit event contract. All common metadata is outside the payload;
/// all event-specific detail is inside a versioned payload. The backend resolves actor,
/// timestamp, correlation and request metadata — callers cannot supply untrusted values.
/// </summary>
public sealed class AuditEventEnvelope
{
    /// <summary>Current version of the envelope contract.</summary>
    public const int CurrentSchemaVersion = 1;

    private const int MaxMetadataLength = 200;

    private AuditEventEnvelope(
        Guid eventId,
        AuditEventType eventType,
        IAuditEventPayload payload,
        Guid? actorUserId,
        AuditActorType actorType,
        string? entityType,
        string? entityId,
        DateTimeOffset occurredAtUtc,
        string? sessionId,
        Guid correlationId,
        AuditRequestSnapshot? request)
    {
        EventId = eventId;
        EventType = eventType;
        Payload = payload;
        ActorUserId = actorUserId;
        ActorType = actorType;
        EntityType = entityType;
        EntityId = entityId;
        OccurredAtUtc = occurredAtUtc;
        SessionId = sessionId;
        CorrelationId = correlationId;
        Request = request;
    }

    /// <summary>Unique identifier of this event.</summary>
    public Guid EventId { get; }

    /// <summary>Centrally defined <c>Category.Action</c> event name.</summary>
    public AuditEventType EventType { get; }

    /// <summary>Category derived from <see cref="EventType"/>.</summary>
    public AuditEventCategory Category => EventType.Category;

    /// <summary>Authenticated user id; null for system and anonymous events.</summary>
    public Guid? ActorUserId { get; }

    /// <summary>How the actor was resolved by the backend.</summary>
    public AuditActorType ActorType { get; }

    /// <summary>Optional entity type this event concerns.</summary>
    public string? EntityType { get; }

    /// <summary>Optional entity id this event concerns.</summary>
    public string? EntityId { get; }

    /// <summary>Server-generated UTC occurrence time.</summary>
    public DateTimeOffset OccurredAtUtc { get; }

    /// <summary>Optional server-issued session identifier.</summary>
    public string? SessionId { get; }

    /// <summary>Correlation id shared by all events produced in one request.</summary>
    public Guid CorrelationId { get; }

    /// <summary>Version of this envelope contract.</summary>
    public int SchemaVersion => CurrentSchemaVersion;

    /// <summary>Versioned, redaction-checked event-specific detail.</summary>
    public IAuditEventPayload Payload { get; }

    /// <summary>Server-resolved request metadata, when the event came from an HTTP request.</summary>
    public AuditRequestSnapshot? Request { get; }

    /// <summary>
    /// Creates and validates an audit event. Non-UTC timestamps are normalized to UTC;
    /// missing correlation ids are generated server-side.
    /// </summary>
    public static AuditEventEnvelope Create(
        AuditEventType eventType,
        IAuditEventPayload payload,
        AuditActorType actorType,
        Guid? actorUserId = null,
        string? entityType = null,
        string? entityId = null,
        DateTimeOffset? occurredAtUtc = null,
        Guid? correlationId = null,
        string? sessionId = null,
        AuditRequestSnapshot? request = null,
        Guid? eventId = null)
    {
        if (!eventType.IsDefined || !AuditEventTypes.IsDefined(eventType))
        {
            throw new ArgumentException("The event type must come from the central audit taxonomy.", nameof(eventType));
        }

        ArgumentNullException.ThrowIfNull(payload);

        if (actorType == AuditActorType.User && actorUserId is null)
        {
            throw new ArgumentException("A user actor requires an ActorUserId resolved by the backend.", nameof(actorUserId));
        }

        if (actorType != AuditActorType.User && actorUserId is not null)
        {
            throw new ArgumentException("Only a user actor may carry an ActorUserId.", nameof(actorUserId));
        }

        if ((entityType is null) != (entityId is null))
        {
            throw new ArgumentException("EntityType and EntityId must be supplied together, or both omitted.", nameof(entityType));
        }

        var normalizedEntityType = NormalizeOptional(entityType, nameof(entityType));
        var normalizedEntityId = NormalizeOptional(entityId, nameof(entityId));
        var normalizedSessionId = NormalizeOptional(sessionId, nameof(sessionId));

        var occurred = (occurredAtUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();

        Guid correlation;
        if (correlationId.HasValue && correlationId.Value != Guid.Empty)
        {
            correlation = correlationId.Value;
        }
        else if (request is not null && request.CorrelationId != Guid.Empty)
        {
            correlation = request.CorrelationId;
        }
        else
        {
            correlation = Guid.NewGuid();
        }

        return new AuditEventEnvelope(
            eventId.HasValue && eventId.Value != Guid.Empty ? eventId.Value : Guid.NewGuid(),
            eventType,
            payload,
            actorUserId,
            actorType,
            normalizedEntityType,
            normalizedEntityId,
            occurred,
            normalizedSessionId,
            correlation,
            request);
    }

    private static string? NormalizeOptional(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxMetadataLength)
        {
            throw new ArgumentException($"Value cannot exceed {MaxMetadataLength} characters.", parameterName);
        }

        return trimmed;
    }
}
