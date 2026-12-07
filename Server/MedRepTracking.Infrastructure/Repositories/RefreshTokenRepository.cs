namespace MedRepTracking.Infrastructure.Repositories;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Entities.Models.Users;
using MedRepTracking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public sealed class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RefreshTokenRepository(AppDbContext context, IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
    }

    public Task<UserRefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        _context.RefreshTokens.FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

    public async Task<IReadOnlyList<UserRefreshToken>> GetActiveByUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _context.RefreshTokens
            .Where(token => token.UserId == userId
                            && token.RevokedAt == null
                            && token.ExpiresAt > _dateTimeProvider.UtcNow)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(UserRefreshToken token, CancellationToken cancellationToken = default) =>
        await _context.RefreshTokens.AddAsync(token, cancellationToken);

    public void Update(UserRefreshToken token) => _context.RefreshTokens.Update(token);

    public void RemoveRange(IEnumerable<UserRefreshToken> tokens) => _context.RefreshTokens.RemoveRange(tokens);
}