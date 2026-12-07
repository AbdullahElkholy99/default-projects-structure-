namespace MedRepTracking.Entities.DomainEvents;

public sealed record PasswordChangedEvent(Guid UserId) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}