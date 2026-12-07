namespace MedRepTracking.Entities.DomainEvents;

using MedRepTracking.Entities.Enums;

public sealed record UserStatusChangedEvent(Guid UserId, UserStatus NewStatus, UserStatus PreviousStatus) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}