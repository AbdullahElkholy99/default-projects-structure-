namespace MedRepTracking.Core.Abstractions.Auth;

using MedRepTracking.Entities.Models.Users;

public interface IRefreshTokenRepository
{
    Task<UserRefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserRefreshToken>> GetActiveByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(UserRefreshToken token, CancellationToken cancellationToken = default);

    void Update(UserRefreshToken token);

    void RemoveRange(IEnumerable<UserRefreshToken> tokens);
}