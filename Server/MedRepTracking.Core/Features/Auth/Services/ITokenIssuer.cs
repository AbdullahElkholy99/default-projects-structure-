namespace MedRepTracking.Core.Features.Auth.Services;

using MedRepTracking.Core.Features.Auth.Responses;
using MedRepTracking.Entities.Models.Users;

/// <summary>
/// Issues access + refresh token pairs and keeps the permission cache in sync.
/// Every authentication path (register, login, external login, refresh rotation) goes
/// through this single service so token rules cannot drift.
/// </summary>
public interface ITokenIssuer
{
    Task<TokenPairResponse> IssueNewPairAsync(ApplicationUser user, string? ipAddress, string? device, CancellationToken cancellationToken = default);

    /// <summary>Rotates the presented refresh token: revokes the old row and returns a fresh pair.</summary>
    Task<TokenPairResponse> RotateRefreshTokenAsync(
        ApplicationUser user,
        UserRefreshToken oldToken,
        string? ipAddress,
        string? device,
        CancellationToken cancellationToken = default);

    Task<UserAuthView> BuildUserViewAsync(ApplicationUser user, CancellationToken cancellationToken = default);
}
