namespace MedRepTracking.Core.Features.Roles.Responses;

/// <summary>List view of a role with its effective permission names.</summary>
public sealed record RoleResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsSystem,
    IReadOnlyList<string> Permissions);

/// <summary>Detail view of a role; exposes permission ids so the assign UI can pre-select.</summary>
public sealed record RoleDetailResponse(
    Guid Id,
    string Name,
    string? Description,
    bool IsSystem,
    IReadOnlyList<Guid> PermissionIds,
    IReadOnlyList<string> Permissions);