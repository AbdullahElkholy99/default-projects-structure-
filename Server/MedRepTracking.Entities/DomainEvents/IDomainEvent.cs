namespace MedRepTracking.Entities.DomainEvents;

/// <summary>
/// Marker for a fact that happened inside the domain. Implemented as plain records so the
/// Domain layer has no dependency on MediatR; the UnitOfWork publishes them after SaveChanges
/// (DomainEventNotification wrapper defined in Application).
/// </summary>
public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}