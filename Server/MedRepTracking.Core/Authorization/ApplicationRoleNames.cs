namespace MedRepTracking.Core.Authorization;

/// <summary>
/// Canonical Identity role names used by authorization policy, provisioning, and seeding.
/// </summary>
public static class ApplicationRoleNames
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Admin = "Admin";

    /// <summary>
    /// Low-privilege role used by self-service account creation and dormant external login.
    /// It carries no application permissions unless an administrator grants them explicitly.
    /// </summary>
    public const string User = "User";
}
