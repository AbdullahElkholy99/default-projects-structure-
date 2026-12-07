namespace MedRepTracking.Core.Features.Users.Commands.AssignPermissionsToUser;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.DomainEvents;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class AssignPermissionsToUserCommandHandler : IRequestHandler<AssignPermissionsToUserCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly IPermissionRepository _permissions;
    private readonly ICurrentUser _currentUser;
    private readonly IPrivilegeDelegationService _privilegeDelegation;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public AssignPermissionsToUserCommandHandler(
        IUserRepository users,
        IPermissionRepository permissions,
        ICurrentUser currentUser,
        IPrivilegeDelegationService privilegeDelegation,
        IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _permissions = permissions;
        _currentUser = currentUser;
        _privilegeDelegation = privilegeDelegation;
        _localizer = localizer;
    }

    public async Task<Result> Handle(AssignPermissionsToUserCommand command, CancellationToken cancellationToken)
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

        var user = await _users.GetByIdAsync(command.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(Error.NotFound(
                "UserIsNotFound",
                _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        // Every supplied permission must exist in the catalog.
        var allPermissions = await _permissions.GetAllAsync(cancellationToken);
        var knownIds = allPermissions.Select(permission => permission.Id).ToHashSet();
        if (command.Assignments.Any(assignment => !knownIds.Contains(assignment.PermissionId)))
        {
            return Result.Failure(Error.Validation(
                "PermissionNotExist",
                _localizer[SharedResourcesKeys.PermissionNotExist]));
        }

        var requestedPermissions = allPermissions
            .Where(p => command.Assignments.Any(a => a.PermissionId == p.Id))
            .ToList();

        var delegation = await _privilegeDelegation.CanAssignDirectPermissionsAsync(actor, user, requestedPermissions, cancellationToken);
        if (delegation.IsFailure)
        {
            return delegation;
        }

        // Set the exact direct-permission set: grant/deny each supplied one, revoke the extras.
        var desired = command.Assignments.ToDictionary(assignment => assignment.PermissionId, assignment => assignment.Access);

        foreach (var assignment in command.Assignments)
        {
            user.GrantPermission(assignment.PermissionId, assignment.Access); // idempotent overwrite
        }

        foreach (var userPermission in user.UserPermissions.ToList())
        {
            if (!desired.ContainsKey(userPermission.PermissionId))
            {
                user.RevokeDirectPermission(userPermission.PermissionId);
            }
        }

        // Ensure permission cache invalidation runs through domain-event dispatch.
        user.AddDomainEvent(new PermissionsChangedEvent(user.Id));

        _users.Update(user);

        return Result.Success();
    }
}