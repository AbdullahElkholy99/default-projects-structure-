namespace MedRepTracking.Entities.DomainEvents;

public sealed record UserRegisteredEvent(Guid UserId, string Email, string UserName) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}