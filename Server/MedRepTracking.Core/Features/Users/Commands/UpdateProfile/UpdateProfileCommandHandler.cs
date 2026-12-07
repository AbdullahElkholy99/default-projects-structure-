namespace MedRepTracking.Core.Features.Users.Commands.UpdateProfile;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, Result>
{
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public UpdateProfileCommandHandler(
        IUserRepository users,
        ICurrentUser currentUser,
        IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _currentUser = currentUser;
        _localizer = localizer;
    }

    public async Task<Result> Handle(UpdateProfileCommand command, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId!.Value;

        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(Error.NotFound(
                "UserIsNotFound",
                _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        user.SetProfile(command.FirstName, command.LastName);
        user.SetPhoneNumber(command.PhoneNumber);

        _users.Update(user);

        return Result.Success();
    }
}