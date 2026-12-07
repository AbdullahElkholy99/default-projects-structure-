namespace MedRepTracking.Core.Abstractions;

/// <summary>Validates an identity token issued by a third-party provider (Google, Facebook, ...).</summary>
public interface IExternalAuthProvider
{
    string ProviderName { get; }

    Task<ExternalAuthUser> ValidateAsync(string idToken, CancellationToken cancellationToken = default);
}