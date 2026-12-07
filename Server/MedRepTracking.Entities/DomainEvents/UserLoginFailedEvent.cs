namespace MedRepTracking.Entities.DomainEvents;

public sealed record UserLoginFailedEvent(string EmailOrUserName) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}