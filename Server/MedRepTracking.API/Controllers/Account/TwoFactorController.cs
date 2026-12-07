namespace MedRepTracking.API.Controllers.Account;

using MedRepTracking.API.Common;
using MedRepTracking.API.Controllers;
using MedRepTracking.Core.Features.Auth.Commands.DisableTwoFactor;
using MedRepTracking.Core.Features.Auth.Commands.EnableTwoFactor;
using MedRepTracking.Core.Features.Auth.Commands.VerifyTwoFactor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

[ApiController]
[Authorize]
[Route("api/auth/2fa")]
[EnableRateLimiting("auth")]
public sealed class TwoFactorController : AppControllerBase
{
    /// <summary>Starts enrollment. Returns the TOTP secret + QR code (secret shown once).</summary>
    [HttpPost("enable")]
    public async Task<IActionResult> Enable(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new EnableTwoFactorCommand(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Confirms enrollment with a TOTP code and returns one-time recovery codes. The shared
    /// secret is read only from the server-held pending enrollment.
    /// </summary>
    [HttpPost("verify")]
    public async Task<IActionResult> Verify([FromBody] VerifyTwoFactorRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new VerifyTwoFactorCommand(request.Code), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Disables MFA after the current password plus a valid authenticator code or unused
    /// recovery code are supplied.
    /// </summary>
    [HttpPost("disable")]
    public async Task<IActionResult> Disable([FromBody] DisableTwoFactorRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DisableTwoFactorCommand(request.Password, request.Code, request.RecoveryCode),
            cancellationToken);
        return result.ToActionResult();
    }
}

/// <summary>Confirmation request containing only the TOTP code from the authenticator app.</summary>
public sealed record VerifyTwoFactorRequest(string Code);

/// <summary>Proof supplied to remove MFA from the authenticated account.</summary>
public sealed record DisableTwoFactorRequest(string? Password, string? Code, string? RecoveryCode);
