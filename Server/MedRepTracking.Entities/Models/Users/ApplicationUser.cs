namespace MedRepTracking.Entities.Models.Users;

using MedRepTracking.Entities.Common;
using MedRepTracking.Entities.DomainEvents;
using MedRepTracking.Entities.Enums;
using MedRepTracking.Entities.Exceptions;
using MedRepTracking.Entities.Models.Permissions;
using Microsoft.AspNetCore.Identity;

/// <summary>
/// Application user replacing the hand-rolled User aggregate.
/// Inherits IdentityUser&lt;Guid&gt; so ASP.NET Core Identity services work out of the box.
/// Implements ISoftDeletable, IAuditable, and IHasDomainEvents directly.
/// Custom properties are kept; Identity-provided ones are from the base class.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>, ISoftDeletable, IAuditable, IHasDomainEvents
{
    private readonly List<IDomainEvent> _domainEvents = new();

    /// <summary>First name of the user.</summary>
    public string? FirstName { get; private set; }

    /// <summary>Last name of the user.</summary>
    public string? LastName { get; private set; }

    /// <summary>Profile image URL.</summary>
    public string? ProfileImageUrl { get; private set; }

    /// <summary>
    /// TOTP secret used to validate the second factor. Only populated while 2FA is enabled.
    /// Identity's TwoFactorEnabled flag lives on the base class.
    /// </summary>
    public string? TwoFactorSecret { get; private set; }

    /// <summary>User status (Active, Inactive, Locked).</summary>
    public UserStatus Status { get; private set; } = UserStatus.Active;

    /// <summary>Last login time (UTC).</summary>
    public DateTimeOffset? LastLoginAt { get; private set; }

    /// <summary>Soft-delete flag. When true, the user cannot sign in.</summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>Soft-delete timestamp.</summary>
    public DateTimeOffset? DeletedAt { get; set; }

    /// <summary>Audit: who created the record.</summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>Audit: when the record was created.</summary>
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>Audit: who last updated the record.</summary>
    public Guid? UpdatedBy { get; set; }

    /// <summary>Audit: when the record was last updated.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Refresh tokens issued for this user.</summary>
    public ICollection<UserRefreshToken> RefreshTokens { get; private set; } = new List<UserRefreshToken>();

    /// <summary>External identity links (Google / Facebook).</summary>
    public ICollection<ExternalLogin> ExternalLogins { get; private set; } = new List<ExternalLogin>();

    /// <summary>Direct permission overrides (grants/denies) on top of role permissions.</summary>
    public ICollection<UserPermission> UserPermissions { get; private set; } = new List<UserPermission>();

    /// <summary>Identity-provided properties inherited from IdentityUser&lt;Guid&gt;:
    /// UserName, NormalizedUserName, Email, NormalizedEmail, PasswordHash, EmailConfirmed,
    /// PhoneNumber, SecurityStamp, ConcurrencyStamp, TwoFactorEnabled, LockoutEnd,
    /// AccessFailedCount.</summary>

    /// <summary>Constructor for EF Core.</summary>
    protected ApplicationUser()
    {
    }

    /// <summary>Full constructor.</summary>
    public ApplicationUser(
        string userName,
        string email,
        string? firstName,
        string? lastName)
    {
        UserName = userName;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
    }

    /// <summary>Raises a domain event and adds it to the internal list.</summary>
    protected void RaiseDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    /// <summary>Sets the profile first and last name.</summary>
    public void SetProfile(string? firstName, string? lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    /// <summary>Sets the contact phone number.</summary>
    public void SetPhoneNumber(string? phoneNumber) => PhoneNumber = phoneNumber;

    /// <summary>Sets the web-relative URL of the signed-in user's profile image.</summary>
    public void SetProfileImageUrl(string? profileImageUrl) => ProfileImageUrl = profileImageUrl;

    /// <summary>Marks the e-mail as verified (used by trusted external providers).</summary>
    public void ConfirmEmail() => EmailConfirmed = true;

    /// <summary>Activate the user account.</summary>
    public void Activate()
    {
        EnsureNotDeleted();
        ChangeStatus(UserStatus.Active);
    }

    /// <summary>Deactivate the user account.</summary>
    public void Deactivate()
    {
        EnsureNotDeleted();
        ChangeStatus(UserStatus.Inactive);
    }

    /// <summary>Lock the account until the supplied instant.</summary>
    public void Lock(DateTimeOffset lockoutEnd)
    {
        EnsureNotDeleted();
        LockoutEnd = lockoutEnd;
        ChangeStatus(UserStatus.Locked);
    }

    /// <summary>Clear any lockout and mark the account active.</summary>
    public void Unlock()
    {
        EnsureNotDeleted();
        LockoutEnd = null;
        AccessFailedCount = 0;
        ChangeStatus(UserStatus.Active);
    }

    /// <summary>
    /// Unlocks the account when the lockout window has elapsed. Returns true when the account
    /// is (now) unlocked, false while the lockout is still in effect.
    /// </summary>
    public bool UnlockIfExpired(DateTimeOffset utcNow)
    {
        if (LockoutEnd is not null && LockoutEnd > utcNow)
        {
            return false;
        }

        if (Status == UserStatus.Locked)
        {
            Unlock();
        }

        return true;
    }

    /// <summary>True when the account is administratively inactive.</summary>
    public bool IsInactive() => Status == UserStatus.Inactive;

    /// <summary>Record a successful login (resets lockout counters, updates last login).</summary>
    public void RecordLogin(DateTimeOffset utcNow, string? ipAddress = null)
    {
        EnsureNotDeleted();
        LastLoginAt = utcNow;
        LockoutEnd = null;
        AccessFailedCount = 0;
        ChangeStatus(UserStatus.Active);
        RaiseDomainEvent(new UserLoggedInEvent(Id, ipAddress));
    }

    /// <summary>Enables TOTP two-factor authentication with the supplied secret.</summary>
    public void EnableTwoFactor(string secret)
    {
        TwoFactorSecret = secret;
        TwoFactorEnabled = true;
    }

    /// <summary>Disables two-factor authentication and forgets the secret.</summary>
    public void DisableTwoFactor()
    {
        TwoFactorSecret = null;
        TwoFactorEnabled = false;
    }

    /// <summary>Links an external provider identity to this account.</summary>
    public void LinkExternalLogin(string provider, string providerKey)
    {
        if (ExternalLogins.Any(login =>
                login.Provider == provider && login.ProviderKey == providerKey))
        {
            return;
        }

        ExternalLogins.Add(new ExternalLogin
        {
            UserId = Id,
            Provider = provider,
            ProviderKey = providerKey,
        });
    }

    /// <summary>Adds or updates a direct permission override.</summary>
    public void GrantPermission(Guid permissionId, PermissionAccess access)
    {
        var existing = UserPermissions.FirstOrDefault(permission => permission.PermissionId == permissionId);
        if (existing is not null)
        {
            existing.Access = access;
            return;
        }

        UserPermissions.Add(new UserPermission
        {
            UserId = Id,
            PermissionId = permissionId,
            Access = access,
        });
    }

    /// <summary>Removes a direct permission override.</summary>
    public void RevokeDirectPermission(Guid permissionId)
    {
        var existing = UserPermissions.FirstOrDefault(permission => permission.PermissionId == permissionId);
        if (existing is not null)
        {
            UserPermissions.Remove(existing);
        }
    }

    /// <summary>Soft-delete the account.</summary>
    public void Delete()
    {
        EnsureNotDeleted();
        IsDeleted = true;
        DeletedAt = DateTimeOffset.UtcNow;
        RaiseDomainEvent(new UserDeletedEvent(Id));
    }

    /// <summary>Ensure the user is not deleted, throwing if they are.</summary>
    private void EnsureNotDeleted()
    {
        if (IsDeleted)
        {
            throw new DomainException("Operation is not allowed on a deleted user.");
        }
    }

    private void ChangeStatus(UserStatus newStatus)
    {
        if (Status == newStatus)
        {
            return;
        }

        var previous = Status;
        Status = newStatus;
        RaiseDomainEvent(new UserStatusChangedEvent(Id, newStatus, previous));
    }

    /// <summary>Add a domain event.</summary>
    public void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    /// <summary>Clear all domain events.</summary>
    public void ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>Domain events raised by this entity.</summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
}
