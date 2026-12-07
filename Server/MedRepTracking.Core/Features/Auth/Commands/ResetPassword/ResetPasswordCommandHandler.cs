namespace MedRepTracking.Core.Features.Auth.Commands.ResetPassword;

using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Models.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using System.Text;

public sealed class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, Result>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserSessionService _sessions;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public ResetPasswordCommandHandler(
        UserManager<ApplicationUser> userManager,
        IUserSessionService sessions,
        IStringLocalizer<SharedResources> localizer)
    {
        _userManager = userManager;
        _sessions = sessions;
        _localizer = localizer;
    }

    public async Task<Result> Handle(ResetPasswordCommand command, CancellationToken cancellationToken)
    {
        if (!TryParseCompositeToken(command.Token, out var userId, out var identityToken))
        {
            return Result.Failure(Error.Validation("Auth.InvalidToken", _localizer[SharedResourcesKeys.InvaildCode]));
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return Result.Failure(Error.NotFound("Auth.UserNotFound", _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        var result = await _userManager.ResetPasswordAsync(user, identityToken, command.NewPassword);
        if (!result.Succeeded)
        {
            return Result.Failure(Error.Validation("Auth.InvalidToken", _localizer[SharedResourcesKeys.InvaildCode]));
        }

        await _sessions.RevokeAllAsync(user.Id, cancellationToken);

        return Result.Success();
    }

    private static bool TryParseCompositeToken(string compositeToken, out Guid userId, out string identityToken)
    {
        userId = Guid.Empty;
        identityToken = string.Empty;

        var separatorIndex = compositeToken.IndexOf('.');
        if (separatorIndex <= 0 || separatorIndex >= compositeToken.Length - 1)
        {
            return false;
        }

        if (!Guid.TryParseExact(compositeToken[..separatorIndex], "N", out userId))
        {
            return false;
        }

        try
        {
            var tokenBytes = WebEncoders.Base64UrlDecode(compositeToken[(separatorIndex + 1)..]);
            identityToken = Encoding.UTF8.GetString(tokenBytes);
            return !string.IsNullOrWhiteSpace(identityToken);
        }
        catch
        {
            return false;
        }
    }
}
