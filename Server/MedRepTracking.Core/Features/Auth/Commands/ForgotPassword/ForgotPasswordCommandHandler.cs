namespace MedRepTracking.Core.Features.Auth.Commands.ForgotPassword;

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

public sealed class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, Result>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailSender _emailSender;
    private readonly ClientOptions _client;
    private readonly ILogger<ForgotPasswordCommandHandler> _logger;

    public ForgotPasswordCommandHandler(
        UserManager<ApplicationUser> userManager,
        IEmailSender emailSender,
        IOptions<ClientOptions> client,
        ILogger<ForgotPasswordCommandHandler> logger)
    {
        _userManager = userManager;
        _emailSender = emailSender;
        _client = client.Value;
        _logger = logger;
    }

    public async Task<Result> Handle(ForgotPasswordCommand command, CancellationToken cancellationToken)
    {
        // Always report success so this endpoint cannot be used to enumerate registered emails.
        var user = await _userManager.FindByEmailAsync(command.Email);
        if (user is null)
        {
            return Result.Success();
        }

        try
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var compositeToken = $"{user.Id:N}.{encodedToken}";
            var resetUrl = $"{_client.BaseUrl.TrimEnd('/')}/reset-password?token={Uri.EscapeDataString(compositeToken)}";

            await _emailSender.SendAsync(
                user.Email!,
                "Reset your password",
                AuthEmailComposer.ResetPassword(resetUrl, user.FirstName ?? user.UserName),
                cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogWarning(exception, "Password-reset email could not be sent to {Email}", user.Email);
        }

        return Result.Success();
    }
}
