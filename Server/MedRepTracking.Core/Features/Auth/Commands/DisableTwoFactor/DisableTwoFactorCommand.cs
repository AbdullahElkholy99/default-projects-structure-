namespace MedRepTracking.Core.Features.Auth.Commands.DisableTwoFactor;

using MedRepTracking.Core.Common;

/// <summary>
/// Removes MFA after the authenticated account proves its current password and either a valid
/// authenticator code or an unused recovery code. No user id or token value is accepted from
/// the caller.
/// </summary>
public sealed record DisableTwoFactorCommand(string? Password, string? Code, string? RecoveryCode) : ICommand;
