namespace MedRepTracking.Core.Features.Permissions.EventHandlers;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.DomainEvents;
using MediatR;

/// <summary>
/// Invalidates the affected user's permission cache when their direct grants/denies change.
/// </summary>
public sealed class PermissionsChangedEventHandler : INotificationHandler<DomainEventNotification<PermissionsChangedEvent>>
{
    private readonly IPermissionCache _permissionCache;

    public PermissionsChangedEventHandler(IPermissionCache permissionCache) => _permissionCache = permissionCache;

    public async Task Handle(DomainEventNotification<PermissionsChangedEvent> notification, CancellationToken cancellationToken) =>
        await _permissionCache.RemoveAsync(notification.DomainEvent.UserId, cancellationToken);
}