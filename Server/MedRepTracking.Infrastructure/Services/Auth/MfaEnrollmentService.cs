namespace MedRepTracking.Infrastructure.Services.Auth;

using System.Security.Cryptography;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Options;
using MedRepTracking.Entities.Models.Users;
using MedRepTracking.Infrastructure.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

/// <summary>
/// Persists pending authenticator enrollments as Data-Protection ciphertext in the scoped
/// unit of work. Reads are no-tracking and consumption is an atomic, conditional delete so a
/// superseded or expired challenge cannot be confirmed.
/// </summary>
public sealed class MfaEnrollmentService : IMfaEnrollmentService
{
    private const string ProtectionPurpose = "AUTH-05.MfaPendingEnrollment.v1";

    private readonly AppDbContext _db;
    private readonly IDateTimeProvider _clock;
    private readonly IOptions<MfaOptions> _options;
    private readonly IDataProtector _protector;
    private readonly string _quotedTableName;

    public MfaEnrollmentService(
        AppDbContext db,
        IDateTimeProvider clock,
        IOptions<MfaOptions> options,
        IDataProtectionProvider dataProtectionProvider)
    {
        _db = db;
        _clock = clock;
        _options = options;
        _protector = dataProtectionProvider.CreateProtector(ProtectionPurpose);
        _quotedTableName = ResolveQuotedTableName(db);
    }

    public async Task StartAsync(Guid userId, string secret, CancellationToken cancellationToken = default)
    {
        var now = _clock.UtcNow;
        var ttlMinutes = Math.Max(1, _options.Value.PendingEnrollmentTtlMinutes);
        var protectedSecret = _protector.Protect(secret);

        // The pipeline transaction contains this delete and the later insert. A failed result
        // therefore restores the previous enrollment rather than leaving a half-replaced state.
#pragma warning disable EF1002 // Table name comes from the EF model, not user input.
        await _db.Database.ExecuteSqlRawAsync(
            $"DELETE FROM {_quotedTableName} WHERE [UserId] = {{0}}",
            new object[] { userId },
            cancellationToken);
#pragma warning restore EF1002

        _db.TwoFactorPendingEnrollments.Add(
            TwoFactorPendingEnrollment.Create(userId, protectedSecret, now, now.AddMinutes(ttlMinutes)));
    }

    public async Task<string?> TryConsumeValidAsync(
        Guid userId,
        Func<string, bool> validateCode,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(validateCode);

        var now = _clock.UtcNow;
        var pending = await _db.TwoFactorPendingEnrollments
            .AsNoTracking()
            .SingleOrDefaultAsync(enrollment => enrollment.UserId == userId, cancellationToken);

        if (pending is null)
        {
            return null;
        }

        // Expired challenges are simply unusable. The command transaction rolls back on a failed
        // result, so cleanup here would be undone; replacement, disable or the next enrollment
        // removes the row.
        if (pending.ExpiresAtUtc <= now)
        {
            return null;
        }

        string secret;
        try
        {
            secret = _protector.Unprotect(pending.ProtectedSecret);
        }
        catch (CryptographicException)
        {
            await InvalidateAsync(userId, cancellationToken);
            return null;
        }

        if (!validateCode(secret))
        {
            return null;
        }

        // Conditional delete proves this is still the current, unexpired challenge even if a
        // replacement or cancellation happened while the code was being validated.
#pragma warning disable EF1002 // Table name comes from the EF model, not user input.
        var deleted = await _db.Database.ExecuteSqlRawAsync(
            $"DELETE FROM {_quotedTableName} WHERE [UserId] = {{0}} AND [Id] = {{1}} AND [ExpiresAtUtc] > {{2}}",
            new object[] { userId, pending.Id, now },
            cancellationToken);
#pragma warning restore EF1002

        return deleted == 1 ? secret : null;
    }

    public async Task InvalidateAsync(Guid userId, CancellationToken cancellationToken = default)
    {
#pragma warning disable EF1002 // Table name comes from the EF model, not user input.
        await _db.Database.ExecuteSqlRawAsync(
            $"DELETE FROM {_quotedTableName} WHERE [UserId] = {{0}}",
            new object[] { userId },
            cancellationToken);
#pragma warning restore EF1002
    }

    private static string ResolveQuotedTableName(AppDbContext db)
    {
        var tableName = db.Model.FindEntityType(typeof(TwoFactorPendingEnrollment))?.GetTableName()
            ?? "TwoFactorPendingEnrollments";
        return $"[{tableName.Replace("]", "]]", StringComparison.Ordinal)}]";
    }
}
