namespace MedRepTracking.Core.Features.Users.Commands.CreateUser;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;
using MedRepTracking.Entities.Models.Users;

public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly ICurrentUser _currentUser;
    private readonly IPrivilegeDelegationService _privilegeDelegation;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public CreateUserCommandHandler(
        IUserRepository users,
        IRoleRepository roles,
        ICurrentUser currentUser,
        IPrivilegeDelegationService privilegeDelegation,
        IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _roles = roles;
        _currentUser = currentUser;
        _privilegeDelegation = privilegeDelegation;
        _localizer = localizer;
    }

    public async Task<Result<Guid>> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var actorId = _currentUser.UserId;
        if (actorId is null)
        {
            return Result.Failure<Guid>(Error.Unauthorized("UnAuthorized", _localizer[SharedResourcesKeys.UnAuthorized]));
        }

        var actor = await _users.GetByIdAsync(actorId.Value, cancellationToken);
        if (actor is null)
        {
            return Result.Failure<Guid>(Error.Unauthorized("UnAuthorized", _localizer[SharedResourcesKeys.UnAuthorized]));
        }

        if (command.RoleIds is null || command.RoleIds.Count != 1)
        {
            return Result.Failure<Guid>(Error.Validation(
                "UserRole.ExactlyOne",
                _localizer[SharedResourcesKeys.ExactlyOneRole]));
        }

        var role = await _roles.GetByIdAsync(command.RoleIds[0], cancellationToken);
        if (role is null || string.IsNullOrWhiteSpace(role.Name))
        {
            return Result.Failure<Guid>(Error.Validation(
                "RoleNotExist",
                _localizer[SharedResourcesKeys.RoleNotExist]));
        }

        var delegation = await _privilegeDelegation.CanCreateUserWithRoleAsync(actor, role, cancellationToken);
        if (delegation.IsFailure)
        {
            return Result.Failure<Guid>(delegation.Error!);
        }

        var user = new ApplicationUser(
            command.UserName,
            command.Email,
            command.FirstName,
            command.LastName);

        user.SetPhoneNumber(command.PhoneNumber);

        try
        {
            var createResult = await _users.CreateAsync(
                user,
                command.Password,
                new[] { role.Name },
                cancellationToken);

            if (!createResult.Succeeded)
            {
                var description = string.Join("; ", createResult.Errors.Select(error => error.Description));
                return Result.Failure<Guid>(Error.Validation("Auth.RegisterFailed", description));
            }

            return Result.Success(user.Id);
        }
        catch (UserRoleInvariantException)
        {
            return Result.Failure<Guid>(Error.Validation(
                "UserRole.Invariant",
                _localizer[SharedResourcesKeys.ExactlyOneRole]));
        }
    }
}
