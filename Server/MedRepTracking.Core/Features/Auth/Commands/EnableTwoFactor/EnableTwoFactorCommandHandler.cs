namespace MedRepTracking.Core.Features.Auth.Commands.EnableTwoFactor;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Features.Auth.Responses;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MediatR;
using Microsoft.Extensions.Localization;

public sealed class EnableTwoFactorCommandHandler : IRequestHandler<EnableTwoFactorCommand, Result<TwoFactorSetupResult>>
{
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;
    private readonly ITotpService _totpService;
    private readonly IMfaEnrollmentService _enrollments;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public EnableTwoFactorCommandHandler(
        IUserRepository users,
        ICurrentUser currentUser,
        ITotpService totpService,
        IMfaEnrollmentService enrollments,
        IStringLocalizer<SharedResources> localizer)
    {
        _users = users;
        _currentUser = currentUser;
        _totpService = totpService;
        _enrollments = enrollments;
        _localizer = localizer;
    }

    public async Task<Result<TwoFactorSetupResult>> Handle(EnableTwoFactorCommand command, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(_currentUser.UserId!.Value, cancellationToken);
        if (user is null)
        {
            return Result.Failure<TwoFactorSetupResult>(
                Error.Unauthorized("Auth.UserNotFound", _localizer[SharedResourcesKeys.UserIsNotFound]));
        }

        if (user.TwoFactorEnabled)
        {
            return Result.Failure<TwoFactorSetupResult>(
                Error.Conflict("Auth.TwoFactorAlreadyEnabled", _localizer[SharedResourcesKeys.AlreadyExists]));
        }

        var secret = _totpService.GenerateSecret();
        await _enrollments.StartAsync(user.Id, secret, cancellationToken);

        var provisioningUri = _totpService.GenerateProvisioningUri(user.Email ?? user.UserName ?? string.Empty, secret);
        var qrCodeBase64 = _totpService.GenerateQrCodeBase64(provisioningUri);

        return Result.Success(new TwoFactorSetupResult(secret, provisioningUri, qrCodeBase64));
    }
}