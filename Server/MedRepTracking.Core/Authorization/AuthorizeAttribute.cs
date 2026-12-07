namespace MedRepTracking.Core.Authorization;

/// <summary>
/// Declarative authorization for commands/queries. Roles and Permissions are pipe-separated
/// sets ("Admin|SuperAdmin", "Users.Read|Users.Update"); any single match passes.
/// Enforced by the AuthorizationBehavior in the MediatR pipeline, so rules hold even when
/// invoked outside a controller.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class AuthorizeAttribute : Attribute
{
    public string? Roles { get; set; }

    public string? Permissions { get; set; }

    public bool RequiresAny => !string.IsNullOrWhiteSpace(Roles) || !string.IsNullOrWhiteSpace(Permissions);
}