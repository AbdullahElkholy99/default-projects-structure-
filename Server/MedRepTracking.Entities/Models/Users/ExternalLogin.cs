namespace MedRepTracking.Entities.Models.Users;

/// <summary>
/// External identity link (Google / Facebook via OAuth/OIDC).
/// </summary>
public class ExternalLogin
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public string Provider { get; set; } = string.Empty;

    public string ProviderKey { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;
}