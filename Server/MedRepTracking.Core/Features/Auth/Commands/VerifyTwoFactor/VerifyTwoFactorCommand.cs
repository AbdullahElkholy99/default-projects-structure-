namespace MedRepTracking.Core.Features.Auth.Commands.VerifyTwoFactor;

using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Auth.Responses;

/// <summary>
/// Confirms 2FA enrollment. The secret is intentionally absent: it is held only by the server
/// from the matching enable request.
/// </summary>
public sealed record VerifyTwoFactorCommand(string Code) : ICommand<TwoFactorVerificationResult>;
