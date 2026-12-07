namespace MedRepTracking.Entities.Audit;

/// <summary>
/// Kind of actor that produced an audit event. An actor is always resolved by the backend;
/// a client never supplies this value.
/// </summary>
public enum AuditActorType
{
    /// <summary>An authenticated application user (ActorUserId must be set).</summary>
    User = 1,

    /// <summary>A trusted background/system process (ActorUserId must be null).</summary>
    System = 2,

    /// <summary>An unauthenticated caller, e.g. a failed login (ActorUserId must be null).</summary>
    Anonymous = 3,
}
