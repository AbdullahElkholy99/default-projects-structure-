namespace MedRepTracking.Core.Features.Users.Commands.ResetUserPassword;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class ResetUserPasswordCommandHandler : IRequestHandler<ResetUserPasswordCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly IUserSessionService _sessions;
    private readonly ICurrentUser _currentUser;
    private readonly IPrivilegeDelegationService _privilegeDelegation;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public ResetUserPasswordCommandHandler(
        IUserRepository users,
        IUserSessionService sessions,
        ICurrentUser currentUser,
        IPrivilegeDelegationService privilegeDelegation,
        IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _sessions = sessions;
        _currentUser = currentUser;
        _privilegeDelegation = privilegeDelegation;
        _localizer = localizer;
    }

    public async Task<Result> Handle(ResetUserPasswordCommand command, CancellationToken cancellationToken)
    {
        var actorId = _currentUser.UserId;
        if (actorId is null)
            return Result.Failure(Error.Unauthorized("UnAuthorized", _localizer[SharedResourcesKeys.UnAuthorized]));

        var actor = await _users.GetByIdAsync(actorId.Value, cancellationToken);
        if (actor is null)
            return Result.Failure(Error.Unauthorized("UnAuthorized", _localizer[SharedResourcesKeys.UnAuthorized]));

        var user = await _users.GetByIdAsync(command.Id, cancellationToken);
        if (user is null)
        {
            return Result.Failure(Error.NotFound(
                "UserIsNotFound",
                _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        var delegation = await _privilegeDelegation.CanModifyUserSecurityStateAsync(
            actor,
            user,
            affectsUsableAdminPopulation: false,
            cancellationToken);
        if (delegation.IsFailure)
            return delegation;

        // Reset through Identity: rotates the security stamp (invalidating live tokens)
        // and keeps the password hash format in sync with the configured hasher.
        var resetResult = await _users.ResetPasswordAsync(user, command.NewPassword, cancellationToken);
        if (!resetResult.Succeeded)
        {
            var description = string.Join("; ", resetResult.Errors.Select(error => error.Description));
            return Result.Failure(Error.Validation("Auth.ResetPasswordFailed", description));
        }

        await _sessions.RevokeAllAsync(user.Id, cancellationToken);

        return Result.Success();
    }
}
