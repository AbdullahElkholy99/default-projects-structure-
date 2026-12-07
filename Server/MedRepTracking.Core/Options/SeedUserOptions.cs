namespace MedRepTracking.Core.Options;

/// <summary>Shared shape for the bootstrap user accounts created by the seeders.</summary>
public abstract class SeedUserOptions
{
    public string Email { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;
}
