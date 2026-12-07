namespace MedRepTracking.Core.Features.Users.Commands.LockUser;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class LockUserCommandHandler : IRequestHandler<LockUserCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly IUserSessionService _sessions;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUser _currentUser;
    private readonly IPrivilegeDelegationService _privilegeDelegation;
    private readonly IUnitOfWork _uow;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public LockUserCommandHandler(
        IUserRepository users,
        IUserSessionService sessions,
        IDateTimeProvider dateTimeProvider,
        ICurrentUser currentUser,
        IPrivilegeDelegationService privilegeDelegation,
        IUnitOfWork uow,
        IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _sessions = sessions;
        _dateTimeProvider = dateTimeProvider;
        _currentUser = currentUser;
        _privilegeDelegation = privilegeDelegation;
        _uow = uow;
        _localizer = localizer;
    }

    public async Task<Result> Handle(LockUserCommand command, CancellationToken cancellationToken)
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

        await using var tx = await _uow.BeginTransactionAsync(cancellationToken);

        var delegation = await _privilegeDelegation.CanModifyUserSecurityStateAsync(actor, user, affectsUsableAdminPopulation: true, cancellationToken);
        if (delegation.IsFailure)
            return delegation;

        var lockoutEnd = command.LockoutMinutes > 0
            ? _dateTimeProvider.UtcNow.AddMinutes(command.LockoutMinutes)
            : _dateTimeProvider.UtcNow.AddYears(100);

        user.Lock(lockoutEnd);
        _users.Update(user);
        await _sessions.RevokeAllAsync(user.Id, cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return Result.Success();
    }
}
