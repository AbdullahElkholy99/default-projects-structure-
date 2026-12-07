namespace MedRepTracking.Infrastructure.Services.Auth;

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MedRepTracking.Core.Abstractions.Auth;
using MedRepTracking.Core.Options;
using MedRepTracking.Entities.Models.Users;
using MedRepTracking.Infrastructure.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

/// <summary>
/// One-time MFA recovery codes stored as Data-Protection ciphertext in Identity's token store.
/// Access is serialized per user with a relational row lock so concurrent redemption of the
/// same code cannot succeed twice.
/// </summary>
public sealed class RecoveryCodeService : IRecoveryCodeService
{
    private const string TokenLoginProvider = "AUTH05.RecoveryCodes";
    private const string TokenName = "Codes";
    private const string ProtectionPurpose = "AUTH-05.RecoveryCodes.v1";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _db;
    private readonly IOptions<MfaOptions> _options;
    private readonly IDataProtector _protector;
    private readonly string _quotedUsersTableName;

    public RecoveryCodeService(
        UserManager<ApplicationUser> userManager,
        AppDbContext db,
        IOptions<MfaOptions> options,
        IDataProtectionProvider dataProtectionProvider)
    {
        _userManager = userManager;
        _db = db;
        _options = options;
        _protector = dataProtectionProvider.CreateProtector(ProtectionPurpose);
        _quotedUsersTableName = ResolveQuotedUsersTableName(db);
    }

    public async Task<IReadOnlyList<string>> GenerateAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await LockUserRowAsync(userId, cancellationToken);

        var user = await FindUserAsync(userId);
        var count = Math.Clamp(_options.Value.RecoveryCodeCount, 1, 20);
        var codes = GenerateDistinctCodes(count);

        var result = await _userManager.SetAuthenticationTokenAsync(
            user,
            TokenLoginProvider,
            TokenName,
            _protector.Protect(JsonSerializer.Serialize(codes)));
        EnsureSucceeded(result);

        return codes;
    }

    public async Task<bool> TryRedeemAsync(
        Guid userId,
        string code,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return false;
        }

        var candidate = Normalize(code);
        await LockUserRowAsync(userId, cancellationToken);

        var user = await FindUserAsync(userId);
        var protectedCodes = await _userManager.GetAuthenticationTokenAsync(
            user,
            TokenLoginProvider,
            TokenName);
        if (string.IsNullOrWhiteSpace(protectedCodes))
        {
            return false;
        }

        List<string>? codes;
        try
        {
            codes = JsonSerializer.Deserialize<List<string>>(_protector.Unprotect(protectedCodes));
        }
        catch (CryptographicException)
        {
            return false;
        }
        catch (JsonException)
        {
            return false;
        }

        if (codes is null)
        {
            return false;
        }

        var matchedIndex = -1;
        for (var index = 0; index < codes.Count; index++)
        {
            if (FixedTimeEquals(codes[index], candidate))
            {
                matchedIndex = index;
            }
        }

        if (matchedIndex < 0)
        {
            return false;
        }

        codes.RemoveAt(matchedIndex);

        IdentityResult result;
        if (codes.Count == 0)
        {
            result = await _userManager.RemoveAuthenticationTokenAsync(user, TokenLoginProvider, TokenName);
        }
        else
        {
            result = await _userManager.SetAuthenticationTokenAsync(
                user,
                TokenLoginProvider,
                TokenName,
                _protector.Protect(JsonSerializer.Serialize(codes)));
        }

        EnsureSucceeded(result);
        return true;
    }

    public async Task InvalidateAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await LockUserRowAsync(userId, cancellationToken);

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return;
        }

        EnsureSucceeded(await _userManager.RemoveAuthenticationTokenAsync(
            user,
            TokenLoginProvider,
            TokenName));
    }

    private async Task<ApplicationUser> FindUserAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            throw new InvalidOperationException("The MFA user no longer exists.");
        }

        return user;
    }

    private async Task LockUserRowAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (!_db.Database.IsRelational())
        {
            return;
        }

        // The command pipeline opens a transaction before handlers run. Holding an update lock
        // on the user row until that transaction ends serializes generation/redemption for the
        // same account without introducing a second session or transaction mechanism.
#pragma warning disable EF1002 // Table name comes from the EF model, not user input.
        await _db.Database.ExecuteSqlRawAsync(
            $"SELECT TOP (1) [Id] FROM {_quotedUsersTableName} WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {{0}}",
            new object[] { userId },
            cancellationToken);
#pragma warning restore EF1002
    }

    private static IReadOnlyList<string> GenerateDistinctCodes(int count)
    {
        var codes = new HashSet<string>(StringComparer.Ordinal);
        while (codes.Count < count)
        {
            var value = Convert.ToHexString(RandomNumberGenerator.GetBytes(5));
            codes.Add($"{value[..5]}-{value[5..]}");
        }

        return codes.ToArray();
    }

    private static string Normalize(string code) =>
        code.Trim().Replace(" ", string.Empty).Replace("-", string.Empty).ToUpperInvariant();

    private static bool FixedTimeEquals(string expected, string actual) =>
        CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(Normalize(expected)),
            Encoding.UTF8.GetBytes(actual));

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(error => error.Description)));
        }
    }

    private static string ResolveQuotedUsersTableName(AppDbContext db)
    {
        var tableName = db.Model.FindEntityType(typeof(ApplicationUser))?.GetTableName() ?? "Users";
        return $"[{tableName.Replace("]", "]]", StringComparison.Ordinal)}]";
    }
}
