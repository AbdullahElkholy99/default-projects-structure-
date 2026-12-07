namespace MedRepTracking.Core.Features.Auth.Commands.RevokeToken;

using MedRepTracking.Core.Common;

/// <summary>Sign-out endpoint. The presented refresh token is revoked (idempotent).</summary>
public sealed record RevokeTokenCommand(string RefreshToken) : ICommand;