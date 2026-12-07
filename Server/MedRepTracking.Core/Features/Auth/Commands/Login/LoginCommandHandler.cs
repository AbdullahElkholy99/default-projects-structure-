namespace MedRepTracking.Core.Features.Auth.Commands.Login;

using MediatR;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Audit;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Features.Auth.Responses;
using MedRepTracking.Core.Features.Auth.Services;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Audit;
using MedRepTracking.Entities.Enums;
using MedRepTracking.Entities.Models.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResult>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserRepository _users;
    private readonly ILoginAttemptVerifier _loginAttemptVerifier;
    private readonly ITotpService _totpService;
    private readonly ITokenIssuer _tokenIssuer;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUser _currentUser;
    private readonly ILoginFailureAuditor _loginFailureAuditor;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public LoginCommandHandler(
        UserManager<ApplicationUser> userManager,
        IUserRepository users,
        ILoginAttemptVerifier loginAttemptVerifier,
        ITotpService totpService,
        ITokenIssuer tokenIssuer,
        IDateTimeProvider dateTimeProvider,
        ICurrentUser currentUser,
        ILoginFailureAuditor loginFailureAuditor,
        IStringLocalizer<SharedResources> localizer)
    {
        _userManager = userManager;
        _users = users;
        _loginAttemptVerifier = loginAttemptVerifier;
        _totpService = totpService;
        _tokenIssuer = tokenIssuer;
        _dateTimeProvider = dateTimeProvider;
        _currentUser = currentUser;
        _loginFailureAuditor = loginFailureAuditor;
        _localizer = localizer;
    }

    public async Task<Result<LoginResult>> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(command.Email);
        if (user is null || user.IsDeleted)
        {
            await _loginFailureAuditor.RecordAsync(
                AuthenticationFailureCategory.InvalidCredentials, cancellationToken);

            return Result.Failure<LoginResult>(
                Error.Unauthorized("Auth.InvalidCredentials", _localizer[SharedResourcesKeys.InvalidCredentials]));
        }

        if (user.Status == UserStatus.Inactive)
        {
            await _loginFailureAuditor.RecordAsync(
                AuthenticationFailureCategory.AccountInactive, cancellationToken);

            return Result.Failure<LoginResult>(
                Error.Unauthorized("Auth.UserInactive", _localizer[SharedResourcesKeys.UserIsInactive]));
        }

        // An administrative lock (or an expired Identity lockout) should not block a
        // legitimate sign-in once its window has elapsed.
        user.UnlockIfExpired(_dateTimeProvider.UtcNow);

        // Step 1: verify the password through an isolated persistence boundary. Identity's
        // failed-access counter and lockout timestamp must be committed even though this
        // command returns a failure Result and the ambient command transaction rolls back.
        var signInResult = await _loginAttemptVerifier.VerifyPasswordAndPersistFailureAsync(
            user.Id,
            command.Password,
            cancellationToken);

        if (signInResult.IsLockedOut || user.Status == UserStatus.Locked)
        {
            await _loginFailureAuditor.RecordAsync(
                AuthenticationFailureCategory.AccountLocked, cancellationToken);

            return Result.Failure<LoginResult>(
                Error.Unauthorized("Auth.AccountLocked", _localizer[SharedResourcesKeys.AccountLocked]));
        }

        if (signInResult.IsNotAllowed)
        {
            await _loginFailureAuditor.RecordAsync(
                AuthenticationFailureCategory.OtherRejection, cancellationToken);

            return Result.Failure<LoginResult>(
                Error.Unauthorized("Auth.EmailNotConfirmed", _localizer[SharedResourcesKeys.EmailNotConfirmed]));
        }

        if (!signInResult.Succeeded)
        {
            await _loginFailureAuditor.RecordAsync(
                AuthenticationFailureCategory.InvalidCredentials, cancellationToken);

            return Result.Failure<LoginResult>(
                Error.Unauthorized("Auth.InvalidCredentials", _localizer[SharedResourcesKeys.InvalidCredentials]));
        }

        // Step 2: TOTP second factor, validated against the secret stored on the user.
        if (user.TwoFactorEnabled)
        {
            if (string.IsNullOrWhiteSpace(command.TwoFactorCode))
            {
                return Result.Success(new LoginResult(RequiresTwoFactor: true, Tokens: null));
            }

            var code = command.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);

            if (string.IsNullOrEmpty(user.TwoFactorSecret) || !_totpService.ValidateCode(user.TwoFactorSecret, code))
            {
                await _loginFailureAuditor.RecordAsync(
                    AuthenticationFailureCategory.InvalidSecondFactor, cancellationToken);

                return Result.Failure<LoginResult>(
                    Error.Unauthorized("Auth.InvalidTwoFactorCode", _localizer[SharedResourcesKeys.InvaildCode]));
            }
        }

        // The verifier's committed transaction may have reset the counter and rotated the
        // concurrency token. Reload before writing login metadata so UpdateAsync uses the
        // authoritative row and its original concurrency value.
        await _users.ReloadAsync(user, cancellationToken);

        // Record login metadata on our custom fields (last login, reset lockout, domain event).
        user.RecordLogin(_dateTimeProvider.UtcNow);
        await _userManager.UpdateAsync(user);

        var tokens = await _tokenIssuer.IssueNewPairAsync(
            user,
            _currentUser.IpAddress,
            command.Device,
            cancellationToken);

        return Result.Success(new LoginResult(RequiresTwoFactor: false, Tokens: tokens));
    }
}
