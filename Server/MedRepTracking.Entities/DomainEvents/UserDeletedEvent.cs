namespace MedRepTracking.Entities.DomainEvents;

/// <summary>Raised when a user account is soft-deleted. Consumers evict caches and write the audit fact.</summary>
public sealed record UserDeletedEvent(Guid UserId) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}