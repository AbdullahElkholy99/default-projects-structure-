namespace MedRepTracking.Core.Options;

/// <summary>Default administrator account created by the seeder. Never hardcoded.</summary>
public sealed class AdminDefaultsOptions
{
    public string Email { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;
}