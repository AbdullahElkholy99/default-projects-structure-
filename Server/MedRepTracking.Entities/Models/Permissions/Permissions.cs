namespace MedRepTracking.Entities.Models.Permissions;

/// <summary>
/// Single source of truth for every application permission. Names use the "resource.action"
/// convention and are stored verbatim in the Permissions table (seeded at startup).
/// References like <c>Permissions.Users.Read</c> are compile-time safe and analyzable.
/// </summary>
public static class Permissions
{
    // Permission catalog administration
    public const string ManagePermissions = "Permissions.Manage";

    public static class Users
    {
        public const string Read = "Users.Read";
        public const string Create = "Users.Create";
        public const string Update = "Users.Update";
        public const string Delete = "Users.Delete";
        public const string ManageRoles = "Users.ManageRoles";
        public const string Activate = "Users.Activate";
        public const string Lock = "Users.Lock";
        public const string ResetPassword = "Users.ResetPassword";
    }

    public static class Roles
    {
        public const string Read = "Roles.Read";
        public const string Create = "Roles.Create";
        public const string Update = "Roles.Update";
        public const string Delete = "Roles.Delete";
        public const string AssignPermissions = "Roles.AssignPermissions";
    }

    public static class Profile
    {
        public const string ReadOwn = "Profile.ReadOwn";
        public const string UpdateOwn = "Profile.UpdateOwn";
    }

    public static class Auth
    {
        public const string Impersonate = "Auth.Impersonate";
    }

    public static class Files
    {
        public const string Upload = "Files.Upload";
        public const string Read = "Files.Read";
        public const string Delete = "Files.Delete";
    }

    public static class Audit
    {
        public const string Read = "Audit.Read";
    }

    /// <summary>Every permission constant, for syncing into the Permissions table at startup.</summary>
    public static IReadOnlyList<string> All() => new[]
    {
        ManagePermissions,

        Users.Read,
        Users.Create,
        Users.Update,
        Users.Delete,
        Users.ManageRoles,
        Users.Activate,
        Users.Lock,
        Users.ResetPassword,

        Roles.Read,
        Roles.Create,
        Roles.Update,
        Roles.Delete,
        Roles.AssignPermissions,

        Profile.ReadOwn,
        Profile.UpdateOwn,

        Auth.Impersonate,

        Files.Upload,
        Files.Read,
        Files.Delete,

        Audit.Read,
    };
}