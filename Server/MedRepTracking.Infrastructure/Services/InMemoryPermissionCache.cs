namespace MedRepTracking.Infrastructure.Services;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

/// <summary>
/// Process-local permission cache. The per-user key holds the effective permission set and is
/// invalidated on every role/permission change. Entries live only for the lifetime of the API
/// process and are lost on restart; the authoritative SQL lookup repopulates them. Fail-closed:
/// cache errors bubble up so broken authorization is never silently treated as success.
/// </summary>
public sealed class InMemoryPermissionCache : IPermissionCache
{
    private const string KeyPrefix = "perm:";

    private readonly IMemoryCache _cache;
    private readonly PermissionCacheOptions _options;

    public InMemoryPermissionCache(IMemoryCache cache, IOptions<PermissionCacheOptions> options)
    {
        _cache = cache;
        _options = options.Value;
    }

    public Task<IReadOnlyList<string>> GetPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_cache.TryGetValue(Key(userId), out IReadOnlyList<string>? permissions) || permissions is null)
        {
            return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());
        }

        // Return a snapshot so callers cannot mutate the cached entry.
        return Task.FromResult<IReadOnlyList<string>>(permissions.ToArray());
    }

    public Task SetAsync(
        Guid userId,
        IReadOnlyList<string> permissions,
        TimeSpan ttl,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var entry = _cache.CreateEntry(Key(userId));
        entry.AbsoluteExpirationRelativeToNow = ttl > TimeSpan.Zero ? ttl : _options.GetPermissionCacheTtl();
        entry.Size = 1;
        entry.Value = permissions.ToArray();

        return Task.CompletedTask;
    }

    public Task RemoveAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _cache.Remove(Key(userId));
        return Task.CompletedTask;
    }

    private string Key(Guid userId) => $"{_options.InstanceName}{KeyPrefix}{userId:N}";
}
