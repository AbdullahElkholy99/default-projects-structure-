namespace MedRepTracking.Entities.DomainEvents;

public sealed record UserLockedOutEvent(Guid UserId, DateTimeOffset LockoutEnd) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}