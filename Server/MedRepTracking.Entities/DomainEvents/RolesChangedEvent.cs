namespace MedRepTracking.Entities.DomainEvents;

/// <summary>Raised when a user's role set changes. Consumer invalidates the user's permission cache.</summary>
public sealed record RolesChangedEvent(Guid UserId) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}