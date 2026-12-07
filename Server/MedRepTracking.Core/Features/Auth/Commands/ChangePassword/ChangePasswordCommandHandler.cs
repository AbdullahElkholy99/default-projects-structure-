namespace MedRepTracking.Core.Features.Auth.Commands.ChangePassword;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Models.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using MedRepTracking.Core.Abstractions.Auth;

public sealed class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Result>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserSessionService _sessions;
    private readonly ICurrentUser _currentUser;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public ChangePasswordCommandHandler(
        UserManager<ApplicationUser> userManager,
        IUserSessionService sessions,
        ICurrentUser currentUser,
        IStringLocalizer<SharedResources> localizer)
    {
        _userManager = userManager;
        _sessions = sessions;
        _currentUser = currentUser;
        _localizer = localizer;
    }

    public async Task<Result> Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
        {
            return Result.Failure(Error.Unauthorized("Auth.UserNotFound", _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        var user = await _userManager.FindByIdAsync(_currentUser.UserId.Value.ToString());
        if (user is null)
        {
            return Result.Failure(Error.Unauthorized("Auth.UserNotFound", _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        var result = await _userManager.ChangePasswordAsync(user, command.CurrentPassword, command.NewPassword);
        if (!result.Succeeded)
        {
            // Treat common wrong-current-password case; otherwise return generic validation failure.
            if (result.Errors.Any(e => e.Code.Contains("PasswordMismatch", StringComparison.OrdinalIgnoreCase)))
            {
                return Result.Failure(Error.Validation("Auth.InvalidCurrentPassword", _localizer[SharedResourcesKeys.PasswordNotCorrect]));
            }

            var description = string.Join("; ", result.Errors.Select(e => e.Description));
            return Result.Failure(Error.Validation("Auth.ChangePasswordFailed", description));
        }

        // Re-sign-in required everywhere after a password change.
        await _sessions.RevokeAllAsync(user.Id, cancellationToken);

        return Result.Success();
    }
}
