namespace MedRepTracking.Core.Abstractions;

using MedRepTracking.Entities.Models.Users;
using Microsoft.AspNetCore.Identity;

/// <summary>
/// Email-confirmation token operations backed by ASP.NET Core Identity.
/// </summary>
public interface IEmailTokenRepository
{
    Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user, CancellationToken cancellationToken = default);

    Task<IdentityResult> ConfirmEmailAsync(ApplicationUser user, string token, CancellationToken cancellationToken = default);

    Task<bool> GetEmailConfirmedAsync(ApplicationUser user, CancellationToken cancellationToken = default);
}
