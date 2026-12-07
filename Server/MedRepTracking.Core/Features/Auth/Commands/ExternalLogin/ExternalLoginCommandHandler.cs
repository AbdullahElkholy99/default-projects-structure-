namespace MedRepTracking.Core.Features.Auth.Commands.ExternalLogin;

using MediatR;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Features.Auth.Responses;
using MedRepTracking.Core.Features.Auth.Services;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Enums;
using MedRepTracking.Entities.Models.Users;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

public sealed class ExternalLoginCommandHandler : IRequestHandler<ExternalLoginCommand, Result<LoginResult>>
{
    private readonly IEnumerable<IExternalAuthProvider> _providers;
    private readonly IUserRepository _users;
    private readonly ITokenIssuer _tokenIssuer;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUser _currentUser;
    private readonly IStringLocalizer<SharedResources> _localizer;
    private readonly ILogger<ExternalLoginCommandHandler> _logger;

    public ExternalLoginCommandHandler(
        IEnumerable<IExternalAuthProvider> providers,
        IUserRepository users,
        ITokenIssuer tokenIssuer,
        IDateTimeProvider dateTimeProvider,
        ICurrentUser currentUser,
        IStringLocalizer<SharedResources> localizer,
        ILogger<ExternalLoginCommandHandler> logger)
    {
        _providers = providers;
        _users = users;
        _tokenIssuer = tokenIssuer;
        _dateTimeProvider = dateTimeProvider;
        _currentUser = currentUser;
        _localizer = localizer;
        _logger = logger;
    }

    public async Task<Result<LoginResult>> Handle(ExternalLoginCommand command, CancellationToken cancellationToken)
    {
        var provider = _providers.FirstOrDefault(candidate =>
            candidate.ProviderName.Equals(command.Provider, StringComparison.OrdinalIgnoreCase));

        if (provider is null)
        {
            return Result.Failure<LoginResult>(
                Error.Validation("Auth.UnknownProvider", _localizer[SharedResourcesKeys.ExternalLoginFailed]));
        }

        ExternalAuthUser externalUser;
        try
        {
            externalUser = await provider.ValidateAsync(command.IdToken, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogWarning(exception, "External token validation failed for provider {Provider}", provider.ProviderName);

            return Result.Failure<LoginResult>(
                Error.Unauthorized("Auth.ExternalLoginFailed", _localizer[SharedResourcesKeys.ExternalLoginFailed]));
        }

        var userResult = await GetOrCreateUserAsync(externalUser, command.Provider, cancellationToken);
        if (userResult.IsFailure)
        {
            return Result.Failure<LoginResult>(userResult.Error!);
        }

        var user = userResult.Value!;

        user.RecordLogin(_dateTimeProvider.UtcNow, _currentUser.IpAddress);
        _users.Update(user);

        var tokens = await _tokenIssuer.IssueNewPairAsync(user, _currentUser.IpAddress, command.Device, cancellationToken);

        return Result.Success(new LoginResult(RequiresTwoFactor: false, Tokens: tokens));
    }

    private async Task<Result<ApplicationUser>> GetOrCreateUserAsync(
        ExternalAuthUser externalUser,
        string providerName,
        CancellationToken cancellationToken)
    {
        var user = await _users.GetByExternalLoginAsync(providerName, externalUser.ProviderKey, cancellationToken);
        if (user is not null)
        {
            var rejection = RejectIfLoginNotAllowed(user);
            if (rejection is not null)
            {
                return Result.Failure<ApplicationUser>(rejection);
            }

            return await EnsureExactlyOneRoleAsync(user, cancellationToken);
        }

        user = await _users.GetByNormalizedEmailAsync(externalUser.Email.ToUpperInvariant(), cancellationToken);

        if (user is null)
        {
            user = new ApplicationUser(
                await NextAvailableUserNameAsync(externalUser.Email, cancellationToken),
                externalUser.Email,
                externalUser.Name,
                lastName: null)
            {
                EmailConfirmed = true, // the identity provider already verified the address
            };

            try
            {
                var createResult = await _users.CreateAsync(
                    user,
                    $"Aa1!{Guid.NewGuid():N}{Guid.NewGuid():N}",
                    new[] { ApplicationRoleNames.User },
                    cancellationToken);

                if (!createResult.Succeeded)
                {
                    var description = string.Join("; ", createResult.Errors.Select(error => error.Description));
                    return Result.Failure<ApplicationUser>(Error.Validation("Auth.ExternalLoginFailed", description));
                }
            }
            catch (UserRoleInvariantException)
            {
                return Result.Failure<ApplicationUser>(Error.Validation(
                    "Auth.ExternalLoginFailed",
                    _localizer[SharedResourcesKeys.RoleNotExist]));
            }
        }
        else
        {
            var rejection = RejectIfLoginNotAllowed(user);
            if (rejection is not null)
            {
                return Result.Failure<ApplicationUser>(rejection);
            }

            // Never repair a legacy invalid account implicitly; it must be corrected explicitly.
            var existingRoleCheck = await EnsureExactlyOneRoleAsync(user, cancellationToken);
            if (existingRoleCheck.IsFailure)
            {
                return existingRoleCheck;
            }

            await _users.AddExternalLoginAsync(user, providerName, externalUser.ProviderKey, cancellationToken);
        }

        return Result.Success(user);
    }

    private async Task<Result<ApplicationUser>> EnsureExactlyOneRoleAsync(
        ApplicationUser user,
        CancellationToken cancellationToken)
    {
        var roles = await _users.GetRoleNamesAsync(user, cancellationToken);
        if (roles.Count == 1)
        {
            return Result.Success(user);
        }

        return Result.Failure<ApplicationUser>(Error.Validation(
            "Auth.UserRoleInvalid",
            _localizer[SharedResourcesKeys.ExactlyOneRole]));
    }

    /// <summary>
    /// Checks live account state before any external-login link or token is issued.
    /// An expired administrative lock is cleared exactly as in the original flow.
    /// </summary>
    private Error? RejectIfLoginNotAllowed(ApplicationUser user)
    {
        if (user.IsDeleted)
        {
            return Error.Unauthorized(
                "Auth.ExternalLoginFailed",
                _localizer[SharedResourcesKeys.ExternalLoginFailed]);
        }

        if (user.Status == UserStatus.Locked && !user.UnlockIfExpired(_dateTimeProvider.UtcNow))
        {
            return Error.Unauthorized("Auth.AccountLocked", _localizer[SharedResourcesKeys.AccountLocked]);
        }

        if (user.IsInactive())
        {
            return Error.Unauthorized("Auth.UserInactive", _localizer[SharedResourcesKeys.UserIsInactive]);
        }

        return null;
    }

    private async Task<string> NextAvailableUserNameAsync(string email, CancellationToken cancellationToken)
    {
        var baseName = email.Split('@', 2)[0];
        var candidate = baseName;
        var suffix = 1;

        while (await _users.ExistsByUserNameAsync(candidate, cancellationToken))
        {
            candidate = $"{baseName}{suffix++}";
        }

        return candidate;
    }
}
