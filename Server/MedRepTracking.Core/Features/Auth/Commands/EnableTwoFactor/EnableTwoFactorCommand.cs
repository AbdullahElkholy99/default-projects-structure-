namespace MedRepTracking.Core.Features.Auth.Commands.EnableTwoFactor;

using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Auth.Responses;

/// <summary>
/// Starts two-factor enrollment. Returns the TOTP secret + QR code; the account is only
/// activated when the user confirms the secret with a valid code (see VerifyTwoFactorCommand).
/// </summary>
public sealed record EnableTwoFactorCommand() : ICommand<TwoFactorSetupResult>;