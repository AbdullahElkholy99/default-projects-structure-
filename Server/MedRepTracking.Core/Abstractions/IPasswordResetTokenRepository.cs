namespace MedRepTracking.Core.Abstractions;

using MedRepTracking.Entities.Models.Users;
using Microsoft.AspNetCore.Identity;

/// <summary>
/// Password-reset token operations backed by ASP.NET Core Identity.
/// </summary>
public interface IPasswordResetTokenRepository
{
    Task<string> GeneratePasswordResetTokenAsync(ApplicationUser user, CancellationToken cancellationToken = default);

    Task<IdentityResult> ResetPasswordAsync(
        ApplicationUser user,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default);
}
