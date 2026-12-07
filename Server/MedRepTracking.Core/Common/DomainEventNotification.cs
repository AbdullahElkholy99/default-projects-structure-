namespace MedRepTracking.Core.Common;

using MedRepTracking.Entities.DomainEvents;
using MediatR;

/// <summary>
/// Wraps a domain event so Application handlers can subscribe through MediatR
/// (<c>INotificationHandler&lt;DomainEventNotification&lt;TEvent&gt;&gt;</c>) while the Domain
/// layer stays free of any MediatR reference.
/// </summary>
public sealed record DomainEventNotification<TDomainEvent>(TDomainEvent DomainEvent) : INotification
    where TDomainEvent : IDomainEvent;