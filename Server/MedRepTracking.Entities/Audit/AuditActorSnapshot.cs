namespace MedRepTracking.Entities.Audit;

/// <summary>Immutable, backend-resolved identity of the actor for an audit event.</summary>
public sealed record AuditActorSnapshot(Guid? UserId, AuditActorType ActorType)
{
    /// <summary>Trusted system actor for background work with no HTTP request.</summary>
    public static AuditActorSnapshot System => new(null, AuditActorType.System);

    /// <summary>Anonymous actor for unauthenticated requests such as a failed login.</summary>
    public static AuditActorSnapshot Anonymous => new(null, AuditActorType.Anonymous);

    /// <summary>Authenticated user actor.</summary>
    public static AuditActorSnapshot ForUser(Guid userId) => new(userId, AuditActorType.User);
}
