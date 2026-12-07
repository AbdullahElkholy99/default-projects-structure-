namespace MedRepTracking.Infrastructure.Repositories;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Entities.Models.Users;
using Microsoft.AspNetCore.Identity;

public sealed class EmailTokenRepository : IEmailTokenRepository
{
    private readonly UserManager<ApplicationUser> _userManager;

    public EmailTokenRepository(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    /// <summary>
    /// Generates an email confirmation token for the user via UserManager.
    /// </summary>
    public Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user, CancellationToken cancellationToken = default) =>
        _userManager.GenerateEmailConfirmationTokenAsync(user);

    /// <summary>
    /// Confirms an email token for the user via UserManager.
    /// </summary>
    public Task<IdentityResult> ConfirmEmailAsync(ApplicationUser user, string token, CancellationToken cancellationToken = default) =>
        _userManager.ConfirmEmailAsync(user, token);

    /// <summary>
    /// Gets the email status for the user.
    /// </summary>
    public Task<bool> GetEmailConfirmedAsync(ApplicationUser user, CancellationToken cancellationToken = default) =>
        _userManager.IsEmailConfirmedAsync(user);
}
