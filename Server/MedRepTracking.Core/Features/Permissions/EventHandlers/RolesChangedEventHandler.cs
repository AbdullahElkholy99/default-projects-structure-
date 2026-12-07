namespace MedRepTracking.Core.Features.Permissions.EventHandlers;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.DomainEvents;
using MediatR;

/// <summary>
/// Invalidates the affected user's permission cache when their role set changes, so the next
/// authorization check recomputes effective permissions instead of serving a stale entry.
/// </summary>
public sealed class RolesChangedEventHandler : INotificationHandler<DomainEventNotification<RolesChangedEvent>>
{
    private readonly IPermissionCache _permissionCache;

    public RolesChangedEventHandler(IPermissionCache permissionCache) => _permissionCache = permissionCache;

    public async Task Handle(DomainEventNotification<RolesChangedEvent> notification, CancellationToken cancellationToken) =>
        await _permissionCache.RemoveAsync(notification.DomainEvent.UserId, cancellationToken);
}