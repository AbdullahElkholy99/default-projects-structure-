namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Immutable audit trail entry written by application event handlers for security-relevant
/// facts (sign-ins, lockouts, role/permission changes, status changes). Deliberately NOT a
/// BaseEntity: audit rows carry their own occurrence timestamp and must not be soft-deleted.
/// </summary>
public class AuditLogEntry
{
    protected AuditLogEntry()
    {
    }

    public Guid Id { get; protected set; } = Guid.NewGuid();

    /// <summary>User who performed the action, when known (a request context exists).</summary>
    public Guid? ActorId { get; protected set; }

    /// <summary>User the action happened to, when applicable.</summary>
    public Guid? TargetUserId { get; protected set; }

    /// <summary>Stable machine-readable action code, e.g. "auth.login", "roles.changed".</summary>
    public string Action { get; protected set; } = string.Empty;

    /// <summary>Resource type the action touched ("User", "Role", "Permission", ...).</summary>
    public string? Resource { get; protected set; }

    public string? Details { get; protected set; }

    public string? IpAddress { get; protected set; }

    public DateTimeOffset OccurredAtUtc { get; protected set; } = DateTimeOffset.UtcNow;

    public static AuditLogEntry Create(
        Guid? actorId,
        Guid? targetUserId,
        string action,
        string? resource,
        string? details,
        string? ipAddress = null) => CreateForEvent(
            Guid.NewGuid(),
            actorId,
            targetUserId,
            action,
            resource,
            details,
            DateTimeOffset.UtcNow,
            ipAddress);

    /// <summary>
    /// Creates a row from a versioned audit envelope. This preserves the envelope event id as
    /// the row id and its server-generated UTC timestamp instead of generating new values.
    /// Legacy callers continue to use <see cref="Create"/>.
    /// </summary>
    public static AuditLogEntry CreateForEvent(
        Guid eventId,
        Guid? actorId,
        Guid? targetUserId,
        string action,
        string? resource,
        string? details,
        DateTimeOffset occurredAtUtc,
        string? ipAddress = null) => new()
    {
        Id = eventId,
        ActorId = actorId,
        TargetUserId = targetUserId,
        Action = action,
        Resource = resource,
        Details = details,
        IpAddress = ipAddress,
        OccurredAtUtc = occurredAtUtc.ToUniversalTime(),
    };
}