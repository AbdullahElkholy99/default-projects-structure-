using MedRepTracking.Core.Abstractions.Auth;

namespace MedRepTracking.Core.Abstractions;

/// <summary>
/// Unit of work. Repositories never call SaveChanges — persistence happens here, together
/// with domain-event dispatch (after the database round-trip).
/// </summary>
public interface IUnitOfWork
{
    IUserRepository Users { get; }

    IRoleRepository Roles { get; }

    IPermissionRepository Permissions { get; }

    IRefreshTokenRepository RefreshTokens { get; }

    IEmailTokenRepository EmailTokens { get; }

    IPasswordResetTokenRepository PasswordResetTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}