namespace MedRepTracking.Core.Features.Auth.Commands.ConfirmEmail;

using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Models.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using System.Text;

public sealed class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, Result>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public ConfirmEmailCommandHandler(
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<SharedResources> localizer)
    {
        _userManager = userManager;
        _localizer = localizer;
    }

    public async Task<Result> Handle(ConfirmEmailCommand command, CancellationToken cancellationToken)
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

        if (user.EmailConfirmed)
        {
            return Result.Failure(Error.Conflict("Auth.EmailAlreadyConfirmed", _localizer[SharedResourcesKeys.EmailAlreadyConfirmed]));
        }

        var result = await _userManager.ConfirmEmailAsync(user, identityToken);
        if (!result.Succeeded)
        {
            return Result.Failure(Error.Validation("Auth.InvalidToken", _localizer[SharedResourcesKeys.InvaildCode]));
        }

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
