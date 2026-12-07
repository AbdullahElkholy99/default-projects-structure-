namespace MedRepTracking.Entities.Models.Roles;

using Microsoft.AspNetCore.Identity;

/// <summary>
/// Application role replacing the hand-rolled Role aggregate.
/// Inherits IdentityRole<Guid> so ASP.NET Core Identity services work out of the box.
/// Keeps the Description property from the original Role.
/// </summary>
public class ApplicationRole : IdentityRole<Guid>
{
    /// <summary>
    /// Description of the role (free-form text).
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// whether this is a system role (cannot be deleted via UI)
    /// </summary>
    public bool IsSystem { get; set; }

    /// <summary>
    /// Constructor for EF Core.
    /// </summary>
    protected ApplicationRole()
    {
    }

    /// <summary>
    /// Full constructor.
    /// </summary>
    public ApplicationRole(string name, string? description = null, bool isSystem = false)
        : base(name)
    {
        Description = description;
        IsSystem = isSystem;
    }
}
