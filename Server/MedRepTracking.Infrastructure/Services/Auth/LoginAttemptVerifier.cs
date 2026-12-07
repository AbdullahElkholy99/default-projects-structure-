namespace MedRepTracking.Infrastructure.Services.Auth;

using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Entities.Models.Users;
using MedRepTracking.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Persists Identity's failed-login security state in its own scope and transaction.
/// The command pipeline's transaction is intentionally not used: it rolls back failed
/// <see cref="MedRepTracking.Core.Result.Result"/> values, which would erase
/// <c>AccessFailedCount</c> and <c>LockoutEnd</c> written by ASP.NET Core Identity.
/// </summary>
public sealed class LoginAttemptVerifier : ILoginAttemptVerifier
{
    private readonly IServiceScopeFactory _scopeFactory;

    public LoginAttemptVerifier(IServiceScopeFactory scopeFactory)
        => _scopeFactory = scopeFactory;

    /// <inheritdoc />
    public async Task<SignInResult> VerifyPasswordAndPersistFailureAsync(
        Guid userId,
        string password,
        CancellationToken cancellationToken = default)
    {
        // A brand-new scope guarantees a brand-new DbContext/UserStore. There is no ambient
        // command transaction here, so only this verifier owns the transaction and commit.
        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<AppDbContext>();

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            // SQL Server serializes attempts for the same account. The command pipeline has
            // already loaded the user for response handling, but that read is complete and
            // holds no thread state; the locked read here is the authoritative one used by
            // SignInManager for the password check and counter increment.
            var user = await LoadUserAsync(db, userId, cancellationToken);
            if (user is null)
            {
                await transaction.CommitAsync(cancellationToken);
                return SignInResult.Failed;
            }

            var signInManager = services.GetRequiredService<SignInManager<ApplicationUser>>();
            var result = await signInManager.CheckPasswordSignInAsync(
                user,
                password,
                lockoutOnFailure: true);

            // The isolated context can only have loaded this one user. Commit unconditionally
            // so a failed password check still persists Identity's counter/lockout update,
            // while a successful check persists its counter reset.
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static async Task<ApplicationUser?> LoadUserAsync(
        AppDbContext db,
        Guid userId,
        CancellationToken cancellationToken)
    {
        if (!db.Database.IsRelational())
        {
            return await db.Users
                .IgnoreQueryFilters()
                .AsTracking()
                .SingleOrDefaultAsync(user => user.Id == userId, cancellationToken);
        }

        var entityType = db.Model.FindEntityType(typeof(ApplicationUser));
        var tableName = entityType?.GetTableName() ?? "Users";
        var quotedTableName = $"[{tableName.Replace("]", "]]", StringComparison.Ordinal)}]";

        // UPDLOCK + HOLDLOCK holds a row lock until the verifier's transaction ends. Concurrent
        // attempts for the same user therefore read the freshly committed counter instead of
        // each writing the same stale increment.
#pragma warning disable EF1002 // Table name comes from the EF model, not user input.
        var sql = $"SELECT * FROM {quotedTableName} WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {{0}}";
#pragma warning restore EF1002

        return await db.Users
            .FromSqlRaw<ApplicationUser>(sql, userId)
            .IgnoreQueryFilters()
            .AsTracking()
            .SingleOrDefaultAsync(cancellationToken);
    }
}
