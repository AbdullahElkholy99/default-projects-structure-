namespace MedRepTracking.API.Controllers.Account;

using MedRepTracking.API.Controllers;
using MedRepTracking.Core.Features.Auth.Responses;
using MedRepTracking.Core.Options;
using MedRepTracking.Core.Result;
using Microsoft.Extensions.Options;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")]
public sealed class AuthController : AppControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var command = new RegisterCommand(
            request.UserName,
            request.Email,
            request.Password,
            request.ConfirmPassword,
            request.FirstName,
            request.LastName);

        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        // The device label is optional; the client may send it as a header so it is stored on
        // the issued refresh token without being duplicated in the request body.
        var device = request.Device ?? Request.Headers["X-Device"].FirstOrDefault();

        var command = new LoginCommand(
            request.Email,
            request.Password,
            request.RememberMe,
            request.TwoFactorCode,
            device);

        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("confirm-email")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ConfirmEmailCommand(request.Token), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("resend-confirmation")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendConfirmation([FromBody] ResendEmailConfirmationRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ResendEmailConfirmationCommand(request.Email), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RefreshTokenCommand(request.RefreshToken, request.Device), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("revoke")]
    [AllowAnonymous]
    public async Task<IActionResult> Revoke([FromBody] RevokeTokenRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RevokeTokenCommand(request.RefreshToken), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var command = new ChangePasswordCommand(request.CurrentPassword, request.NewPassword, request.ConfirmPassword);

        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ForgotPasswordCommand(request.Email), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var command = new ResetPasswordCommand(request.Token, request.NewPassword, request.ConfirmPassword);

        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("external/{provider}")]
    [AllowAnonymous]
    public async Task<IActionResult> ExternalLogin([FromRoute] string provider, [FromBody] ExternalLoginRequest request, CancellationToken cancellationToken)
    {
        var feature = HttpContext.RequestServices
            .GetRequiredService<IOptions<ExternalAuthFeatureOptions>>()
            .Value;

        if (!feature.ExternalProvidersEnabled)
        {
            var disabled = Result<LoginResult>.Failure(
                Error.Forbidden("Auth.ExternalAuthDisabled", "External authentication is disabled."));
            return disabled.ToActionResult(HttpContext);
        }

        var result = await _mediator.Send(new ExternalLoginCommand(provider, request.IdToken, request.Device), cancellationToken);
        return result.ToActionResult();
    }
}

public sealed record RegisterRequest(
    string UserName,
    string Email,
    string Password,
    string ConfirmPassword,
    string? FirstName,
    string? LastName);

public sealed record LoginRequest(
    string Email,
    string Password,
    bool RememberMe = false,
    string? TwoFactorCode = null,
    string? Device = null);

public sealed record ConfirmEmailRequest(string Token);

public sealed record ResendEmailConfirmationRequest(string Email);

public sealed record RefreshTokenRequest(string RefreshToken, string? Device);

public sealed record RevokeTokenRequest(string RefreshToken);

public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmPassword);

public sealed record ForgotPasswordRequest(string Email);

public sealed record ResetPasswordRequest(string Token, string NewPassword, string ConfirmPassword);

public sealed record ExternalLoginRequest(string IdToken, string? Device);