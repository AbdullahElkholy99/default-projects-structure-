namespace MedRepTracking.Entities.DomainEvents;

public sealed record RoleUnassignedEvent(Guid UserId, string RoleName) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}