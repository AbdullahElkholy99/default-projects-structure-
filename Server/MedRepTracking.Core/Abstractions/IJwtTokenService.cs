namespace MedRepTracking.Core.Abstractions;

using MedRepTracking.Entities.Models.Users;

public interface IJwtTokenService
{
    Task<string> CreateAccessTokenAsync(
        ApplicationUser user,
        IEnumerable<string> roles,
        IEnumerable<string>? permissions = null,
        CancellationToken cancellationToken = default);

    /// <summary>Generates a cryptographically random raw refresh-token value.</summary>
    string GenerateRefreshToken();

    /// <summary>Computes the persistence hash of a raw token value (only hashes are stored).</summary>
    string HashToken(string rawToken);
}
