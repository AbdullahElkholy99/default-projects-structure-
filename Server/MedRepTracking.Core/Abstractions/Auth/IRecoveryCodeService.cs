namespace MedRepTracking.Core.Abstractions.Auth;

/// <summary>
/// Issues, validates and invalidates one-time MFA recovery codes through Identity's token
/// store. Codes are protected at rest and consumed exactly once.
/// </summary>
public interface IRecoveryCodeService
{
    /// <summary>Replaces all recovery codes for the user and returns the new plaintext codes.</summary>
    Task<IReadOnlyList<string>> GenerateAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Atomically redeems one unused code for the user.</summary>
    Task<bool> TryRedeemAsync(Guid userId, string code, CancellationToken cancellationToken = default);

    /// <summary>Invalidates every remaining recovery code for the user.</summary>
    Task InvalidateAllAsync(Guid userId, CancellationToken cancellationToken = default);
}
