namespace MedRepTracking.Entities.Models.Permissions;

/// <summary>
/// A permission row synced from the static permissions catalog (seeded at startup).
/// Name follows the "resource.action" convention, e.g. "Users.Read".
/// </summary>
public class Permission
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string? Group { get; set; }

    public string? Description { get; set; }
}