namespace MedRepTracking.Core.Features.Auth.Services;

/// <summary>Builds the HTML bodies for transactional auth emails. Simple templates, no engine.</summary>
public static class AuthEmailComposer
{
    public const string ConfirmEmailPurpose = "confirm-email";

    public const string ResetPasswordPurpose = "reset-password";

    public static string ConfirmEmail(string confirmUrl, string? displayName)
    {
        var name = string.IsNullOrWhiteSpace(displayName) ? "there" : displayName;

        return $"""
                <h2>Welcome, {name}!</h2>
                <p>Please confirm your email address to activate your account.</p>
                <p><a href="{confirmUrl}">Confirm my email</a></p>
                <p>If the button does not work, copy this link: {confirmUrl}</p>
                <p>This link expires in 24 hours.</p>
                """;
    }

    public static string ResetPassword(string resetUrl, string? displayName)
    {
        var name = string.IsNullOrWhiteSpace(displayName) ? "there" : displayName;

        return $"""
                <h2>Reset your password</h2>
                <p>Hi {name}, we received a request to reset your password.</p>
                <p><a href="{resetUrl}">Reset my password</a></p>
                <p>If the button does not work, copy this link: {resetUrl}</p>
                <p>This link expires in 24 hours. If you did not request this, you can ignore this email.</p>
                """;
    }
}