namespace MedRepTracking.Core.Features.Permissions.EventHandlers;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.DomainEvents;
using MediatR;

/// <summary>
/// Invalidates the permission cache of every user holding a role whose permission set changed.
/// A role-wide change affects all its members, so the cache cannot be removed key-by-key from
/// the event alone; the repository resolves the affected user ids.
/// </summary>
public sealed class RolePermissionsChangedEventHandler : INotificationHandler<DomainEventNotification<RolePermissionsChangedEvent>>
{
    private readonly IPermissionCache _permissionCache;
    private readonly IPermissionRepository _permissions;

    public RolePermissionsChangedEventHandler(IPermissionCache permissionCache, IPermissionRepository permissions)
    {
        _permissionCache = permissionCache;
        _permissions = permissions;
    }

    public async Task Handle(DomainEventNotification<RolePermissionsChangedEvent> notification, CancellationToken cancellationToken)
    {
        var roleId = notification.DomainEvent.RoleId;

        var userIds = await _permissions.GetUserIdsByRoleAsync(roleId, cancellationToken);

        foreach (var userId in userIds)
        {
            await _permissionCache.RemoveAsync(userId, cancellationToken);
        }
    }
}