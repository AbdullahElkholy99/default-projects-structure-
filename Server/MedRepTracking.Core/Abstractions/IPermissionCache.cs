namespace MedRepTracking.Core.Abstractions;

/// <summary>
/// Permission cache (strategy B: permissions are NOT embedded in tokens). Backed by an
/// in-memory cache in Infrastructure. Invalidated on every role/permission change so updates
/// apply immediately on the instance handling the request.
/// </summary>
public interface IPermissionCache
{
    Task<IReadOnlyList<string>> GetPermissionsAsync(Guid userId, CancellationToken cancellationToken = default);

    Task SetAsync(Guid userId, IReadOnlyList<string> permissions, TimeSpan ttl, CancellationToken cancellationToken = default);

    Task RemoveAsync(Guid userId, CancellationToken cancellationToken = default);
}