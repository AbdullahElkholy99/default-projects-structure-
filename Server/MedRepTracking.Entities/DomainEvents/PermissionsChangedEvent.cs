namespace MedRepTracking.Entities.DomainEvents;

/// <summary>Raised when a user's direct permissions (grants/denies) change. Consumer invalidates the user's cache.</summary>
public sealed record PermissionsChangedEvent(Guid UserId) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}