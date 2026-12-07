namespace MedRepTracking.Infrastructure.Repositories;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Entities.Models.Users;
using Microsoft.AspNetCore.Identity;

public sealed class PasswordResetTokenRepository : IPasswordResetTokenRepository
{
    private readonly UserManager<ApplicationUser> _userManager;

    public PasswordResetTokenRepository(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    /// <summary>
    /// Generates a password reset token for the user via UserManager.
    /// </summary>
    public Task<string> GeneratePasswordResetTokenAsync(ApplicationUser user, CancellationToken cancellationToken = default) =>
        _userManager.GeneratePasswordResetTokenAsync(user);

    /// <summary>
    /// Resets the password for the user via UserManager.
    /// </summary>
    public Task<IdentityResult> ResetPasswordAsync(
        ApplicationUser user,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default) =>
        _userManager.ResetPasswordAsync(user, token, newPassword);
}
