namespace MedRepTracking.Entities.DomainEvents;

public sealed record UserLoggedInEvent(Guid UserId, string? IpAddress) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}