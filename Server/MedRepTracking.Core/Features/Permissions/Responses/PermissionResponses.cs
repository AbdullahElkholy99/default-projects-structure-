namespace MedRepTracking.Core.Features.Permissions.Responses;

/// <summary>Permission catalog entry used to render assignable permission checklists.</summary>
public sealed record PermissionResponse(Guid Id, string Name, string? Group, string? Description);