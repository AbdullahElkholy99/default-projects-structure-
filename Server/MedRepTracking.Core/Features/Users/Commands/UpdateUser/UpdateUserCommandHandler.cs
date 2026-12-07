namespace MedRepTracking.Core.Features.Users.Commands.UpdateUser;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;
    private readonly IPrivilegeDelegationService _privilegeDelegation;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public UpdateUserCommandHandler(
        IUserRepository users,
        ICurrentUser currentUser,
        IPrivilegeDelegationService privilegeDelegation,
        IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _currentUser = currentUser;
        _privilegeDelegation = privilegeDelegation;
        _localizer = localizer;
    }

    public async Task<Result> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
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

        user.SetProfile(command.FirstName, command.LastName);
        user.SetPhoneNumber(command.PhoneNumber);

        _users.Update(user);

        return Result.Success();
    }
}
