namespace MedRepTracking.Entities.DomainEvents;

/// <summary>Raised when a role's permission set changes. Consumer invalidates the cache of every user holding that role.</summary>
public sealed record RolePermissionsChangedEvent(Guid RoleId) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}