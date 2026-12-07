namespace MedRepTracking.Core.Features.Roles.Commands.AssignPermissionsToRole;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Common;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.DomainEvents;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class AssignPermissionsToRoleCommandHandler : IRequestHandler<AssignPermissionsToRoleCommand, Result>
{
    private readonly IRoleRepository _roles;
    private readonly IPermissionRepository _permissions;
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;
    private readonly IPrivilegeDelegationService _privilegeDelegation;
    private readonly IPublisher _publisher;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public AssignPermissionsToRoleCommandHandler(
        IRoleRepository roles,
        IPermissionRepository permissions,
        IUserRepository users,
        ICurrentUser currentUser,
        IPrivilegeDelegationService privilegeDelegation,
        IPublisher publisher,
        IStringLocalizer<SharedResources> localizer)
    {
        _roles = roles;
        _permissions = permissions;
        _users = users;
        _currentUser = currentUser;
        _privilegeDelegation = privilegeDelegation;
        _publisher = publisher;
        _localizer = localizer;
    }

    public async Task<Result> Handle(AssignPermissionsToRoleCommand command, CancellationToken cancellationToken)
    {
        var actorId = _currentUser.UserId;
        if (actorId is null)
        {
            return Result.Failure(Error.Unauthorized("UnAuthorized", _localizer[SharedResourcesKeys.UnAuthorized]));
        }

        var actor = await _users.GetByIdAsync(actorId.Value, cancellationToken);
        if (actor is null)
        {
            return Result.Failure(Error.Unauthorized("UnAuthorized", _localizer[SharedResourcesKeys.UnAuthorized]));
        }

        var role = await _roles.GetByIdAsync(command.RoleId, cancellationToken);
        if (role is null)
        {
            return Result.Failure(Error.NotFound(
                "RoleNotExist",
                _localizer[SharedResourcesKeys.RoleNotExist]));
        }

        // Every supplied permission id must exist in the catalog.
        var catalog = await _permissions.GetAllAsync(cancellationToken);
        var permissionsById = catalog.ToDictionary(permission => permission.Id);

        var unknownIds = command.PermissionIds
            .Distinct()
            .Where(id => !permissionsById.ContainsKey(id))
            .ToArray();

        if (unknownIds.Length > 0)
        {
            return Result.Failure(Error.Validation(
                "PermissionNotExist",
                _localizer[SharedResourcesKeys.PermissionNotExist]));
        }

        var requestedPermissions = command.PermissionIds
            .Distinct()
            .Select(id => permissionsById[id])
            .ToList();

        var delegation = await _privilegeDelegation.CanAssignRolePermissionsAsync(actor, role, requestedPermissions, cancellationToken);
        if (delegation.IsFailure)
        {
            return delegation;
        }

        // Role permissions are stored as Identity role claims keyed by permission name.
        var permissionNames = requestedPermissions
            .Select(permission => permission.Name)
            .ToArray();

        await _roles.SetPermissionsAsync(command.RoleId, permissionNames, cancellationToken);

        // Invalidate cached effective permissions for all users in the affected role.
        await _publisher.Publish(new DomainEventNotification<RolePermissionsChangedEvent>(new RolePermissionsChangedEvent(command.RoleId)), cancellationToken);

        return Result.Success();
    }
}
