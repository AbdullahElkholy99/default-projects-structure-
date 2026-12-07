namespace MedRepTracking.Core.Features.Users.Commands.AssignRolesToUser;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Common;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.DomainEvents;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class AssignRolesToUserCommandHandler : IRequestHandler<AssignRolesToUserCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IUserSessionService _sessions;
    private readonly IPublisher _publisher;
    private readonly ICurrentUser _currentUser;
    private readonly IPrivilegeDelegationService _privilegeDelegation;
    private readonly IUnitOfWork _uow;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public AssignRolesToUserCommandHandler(
        IUserRepository users,
        IRoleRepository roles,
        IUserSessionService sessions,
        IPublisher publisher,
        ICurrentUser currentUser,
        IPrivilegeDelegationService privilegeDelegation,
        IUnitOfWork uow,
        IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _roles = roles;
        _sessions = sessions;
        _publisher = publisher;
        _currentUser = currentUser;
        _privilegeDelegation = privilegeDelegation;
        _uow = uow;
        _localizer = localizer;
    }

    public async Task<Result> Handle(AssignRolesToUserCommand command, CancellationToken cancellationToken)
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

        if (command.RoleIds is null || command.RoleIds.Count != 1)
        {
            return Result.Failure(Error.Validation(
                "UserRole.ExactlyOne",
                _localizer[SharedResourcesKeys.ExactlyOneRole]));
        }

        var role = await _roles.GetByIdAsync(command.RoleIds[0], cancellationToken);
        if (role is null || string.IsNullOrWhiteSpace(role.Name))
        {
            return Result.Failure(Error.Validation(
                "RoleNotExist",
                _localizer[SharedResourcesKeys.RoleNotExist]));
        }

        await using var tx = await _uow.BeginTransactionAsync(cancellationToken);

        var delegation = await _privilegeDelegation.CanAssignRoleAsync(actor, user, role, cancellationToken);
        if (delegation.IsFailure)
        {
            return delegation;
        }

        try
        {
            await _users.SetRolesAsync(user, new[] { role.Name }, cancellationToken);
        }
        catch (UserRoleInvariantException)
        {
            return Result.Failure(Error.Validation(
                "UserRole.Invariant",
                _localizer[SharedResourcesKeys.ExactlyOneRole]));
        }

        // Role state is embedded in access tokens, so rotate the stamp and revoke refresh
        // sessions to prevent stale authorizations after a role change.
        await _users.UpdateSecurityStampAsync(user, cancellationToken);
        await _sessions.RevokeAllAsync(user.Id, cancellationToken);

        // Invalidate cached effective permissions so subsequent requests use authoritative role state.
        await _publisher.Publish(new DomainEventNotification<RolesChangedEvent>(new RolesChangedEvent(user.Id)), cancellationToken);

        await tx.CommitAsync(cancellationToken);
        return Result.Success();
    }
}
