namespace MedRepTracking.Core.Features.Users.Responses;

using MedRepTracking.Entities.Enums;

/// <summary>List row of a user with the roles they belong to.</summary>
public sealed record UserResponse(
    Guid Id,
    string UserName,
    string Email,
    string? FirstName,
    string? LastName,
    string? PhoneNumber,
    UserStatus Status,
    bool EmailConfirmed,
    bool TwoFactorEnabled,
    DateTimeOffset? LastLoginAt,
    IReadOnlyList<string> Roles);

/// <summary>Full user record for the management page, including role + direct-permission overrides.</summary>
public sealed record UserDetailResponse(
    Guid Id,
    string UserName,
    string Email,
    string? FirstName,
    string? LastName,
    string? PhoneNumber,
    UserStatus Status,
    bool EmailConfirmed,
    bool TwoFactorEnabled,
    DateTimeOffset? LastLoginAt,
    DateTimeOffset? LockoutEnd,
    DateTimeOffset CreatedAt,
    IReadOnlyList<RoleRefResponse> Roles,
    IReadOnlyList<DirectPermissionResponse> DirectPermissions,
    string? DomainProfileType = null,
    Guid? DomainMedRepId = null,
    Guid? DomainManagerId = null,
    string? AssociatedManagerName = null,
    int? ManagedMedRepsCount = null);

public sealed record RoleRefResponse(Guid Id, string Name);

public sealed record DirectPermissionResponse(Guid PermissionId, string PermissionName, PermissionAccess Access);

/// <summary>What the signed-in user sees on their own profile page.</summary>
public sealed record CurrentUserProfileResponse(
    Guid Id,
    string UserName,
    string Email,
    string? FirstName,
    string? LastName,
    string? PhoneNumber,
    bool EmailConfirmed,
    bool TwoFactorEnabled,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    string? ProfileImageUrl = null);