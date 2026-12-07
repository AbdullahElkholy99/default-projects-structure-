namespace MedRepTracking.Core.Features.Auth.Commands.Login;

using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Auth.Responses;

/// <summary>
/// Authenticates a user with e-mail + password. When the account has 2FA enabled the first
/// call returns <see cref="LoginResult.RequiresTwoFactor"/> and the client retries with
/// <see cref="TwoFactorCode"/> supplied.
/// </summary>
public sealed record LoginCommand(
    string Email,
    string Password,
    bool RememberMe = false,
    string? TwoFactorCode = null,
    string? Device = null) : ICommand<LoginResult>;
