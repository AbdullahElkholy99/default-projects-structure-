namespace MedRepTracking.Entities.Common;

using MedRepTracking.Entities.DomainEvents;

/// <summary>
/// Marker interface for entities that raise domain events.
/// </summary>
public interface IHasDomainEvents
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}
