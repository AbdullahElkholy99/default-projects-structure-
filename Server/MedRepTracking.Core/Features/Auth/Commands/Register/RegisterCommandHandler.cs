namespace MedRepTracking.Core.Features.Auth.Commands.Register;

using MediatR;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Features.Auth.Services;
using MedRepTracking.Core.Options;
using MedRepTracking.Core.Resources;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Models.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text;

public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserRepository _users;
    private readonly IEmailSender _emailSender;
    private readonly ClientOptions _client;
    private readonly IStringLocalizer<SharedResources> _localizer;
    private readonly ILogger<RegisterCommandHandler> _logger;

    public RegisterCommandHandler(
        UserManager<ApplicationUser> userManager,
        IUserRepository users,
        IEmailSender emailSender,
        IOptions<ClientOptions> client,
        IStringLocalizer<SharedResources> localizer,
        ILogger<RegisterCommandHandler> logger)
    {
        _userManager = userManager;
        _users = users;
        _emailSender = emailSender;
        _client = client.Value;
        _localizer = localizer;
        _logger = logger;
    }

    public async Task<Result> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        var existingByEmail = await _userManager.FindByEmailAsync(command.Email);
        if (existingByEmail is not null)
        {
            return Result.Failure(Error.Conflict("Auth.EmailExists", _localizer[SharedResourcesKeys.EmailIsExist]));
        }

        var existingByUserName = await _userManager.FindByNameAsync(command.UserName);
        if (existingByUserName is not null)
        {
            return Result.Failure(Error.Conflict("Auth.UserNameExists", _localizer[SharedResourcesKeys.UserNameIsExist]));
        }

        var user = new ApplicationUser(command.UserName, command.Email, command.FirstName, command.LastName);
        user.EmailConfirmed = false;

        try
        {
            // Self-registration uses the existing low-privilege external-login default role.
            // No account row is left behind when that role is missing or invalid.
            var createResult = await _users.CreateAsync(
                user,
                command.Password,
                new[] { ApplicationRoleNames.User },
                cancellationToken);

            if (!createResult.Succeeded)
            {
                var description = string.Join("; ", createResult.Errors.Select(e => e.Description));
                return Result.Failure(Error.Validation("Auth.RegisterFailed", description));
            }
        }
        catch (UserRoleInvariantException)
        {
            return Result.Failure(Error.Validation(
                "Auth.RegisterFailed",
                _localizer[SharedResourcesKeys.RoleNotExist]));
        }

        await SendConfirmationEmailAsync(user, cancellationToken);

        return Result.Success();
    }

    private async Task SendConfirmationEmailAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        try
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var compositeToken = $"{user.Id:N}.{encodedToken}";
            var confirmUrl = $"{_client.BaseUrl.TrimEnd('/')}/confirm-email?token={Uri.EscapeDataString(compositeToken)}";

            await _emailSender.SendAsync(
                user.Email!,
                "Confirm your email",
                AuthEmailComposer.ConfirmEmail(confirmUrl, user.FirstName ?? user.UserName),
                cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogWarning(exception, "Confirmation email could not be sent to {Email}", user.Email);
        }
    }
}
