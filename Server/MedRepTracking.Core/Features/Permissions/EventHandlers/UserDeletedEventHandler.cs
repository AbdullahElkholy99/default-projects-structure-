namespace MedRepTracking.Core.Features.Permissions.EventHandlers;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.DomainEvents;
using MediatR;

/// <summary>
/// Evicts the deleted user's permission cache so a stale grant cannot survive the account's
/// removal.
/// </summary>
public sealed class UserDeletedEventHandler : INotificationHandler<DomainEventNotification<UserDeletedEvent>>
{
    private readonly IPermissionCache _permissionCache;

    public UserDeletedEventHandler(IPermissionCache permissionCache) => _permissionCache = permissionCache;

    public async Task Handle(DomainEventNotification<UserDeletedEvent> notification, CancellationToken cancellationToken) =>
        await _permissionCache.RemoveAsync(notification.DomainEvent.UserId, cancellationToken);
}