namespace MedRepTracking.Core.Features.Auth.Commands.RefreshToken;

using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Auth.Responses;

/// <summary>
/// Rotates a refresh token: the presented token is revoked and a fresh access/refresh pair is
/// issued. Reuse of an already-revoked token revokes the whole token family.
/// </summary>
public sealed record RefreshTokenCommand(string RefreshToken, string? Device = null) : ICommand<LoginResult>;
