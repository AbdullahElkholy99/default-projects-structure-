namespace MedRepTracking.Core.Features.Auth.Commands.ResendEmailConfirmation;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Features.Auth.Services;
using MedRepTracking.Core.Options;
using MedRepTracking.Core.Result;
using MedRepTracking.Entities.Models.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text;

public sealed class ResendEmailConfirmationCommandHandler : IRequestHandler<ResendEmailConfirmationCommand, Result>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailSender _emailSender;
    private readonly ClientOptions _client;
    private readonly ILogger<ResendEmailConfirmationCommandHandler> _logger;

    public ResendEmailConfirmationCommandHandler(
        UserManager<ApplicationUser> userManager,
        IEmailSender emailSender,
        IOptions<ClientOptions> client,
        ILogger<ResendEmailConfirmationCommandHandler> logger)
    {
        _userManager = userManager;
        _emailSender = emailSender;
        _client = client.Value;
        _logger = logger;
    }

    public async Task<Result> Handle(ResendEmailConfirmationCommand command, CancellationToken cancellationToken)
    {
        // Always report success so the endpoint cannot be used to enumerate registered emails.
        var user = await _userManager.FindByEmailAsync(command.Email);
        if (user is null || user.EmailConfirmed)
        {
            return Result.Success();
        }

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
            _logger.LogWarning(exception, "Confirmation email could not be resent to {Email}", user.Email);
        }

        return Result.Success();
    }
}
