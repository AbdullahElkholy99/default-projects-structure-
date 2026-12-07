namespace MedRepTracking.Core.Behaviors;

using System.Reflection;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Exceptions;
using MedRepTracking.Core.Options;
using MediatR;
using Microsoft.Extensions.Options;

public sealed class AuthorizationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IBaseRequest
{
    private readonly ICurrentUser _currentUser;
    private readonly IPermissionCache _permissionCache;
    private readonly IPermissionRepository _permissions;
    private readonly PermissionCacheOptions _permissionCacheOptions;

    public AuthorizationBehavior(
        ICurrentUser currentUser,
        IPermissionCache permissionCache,
        IPermissionRepository permissions,
        IOptions<PermissionCacheOptions> permissionCacheOptions)
    {
        _currentUser = currentUser;
        _permissionCache = permissionCache;
        _permissions = permissions;
        _permissionCacheOptions = permissionCacheOptions.Value;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var attribute = typeof(TRequest).GetCustomAttribute<AuthorizeAttribute>();

        if (attribute is null || !attribute.RequiresAny)
        {
            return await next();
        }

        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            throw new UnauthorizedAccessException("Authentication is required for this operation.");
        }

        if (!string.IsNullOrWhiteSpace(attribute.Roles)
            && !Split(attribute.Roles).Any(role => _currentUser.Roles.Contains(role, StringComparer.OrdinalIgnoreCase)))
        {
            throw new ForbiddenAccessException("You do not have a required role for this operation.");
        }

        if (!string.IsNullOrWhiteSpace(attribute.Permissions))
        {
            var userPermissions = await GetEffectivePermissionsAsync(_currentUser.UserId.Value, cancellationToken);

            if (!Split(attribute.Permissions).Any(required => userPermissions.Contains(required, StringComparer.OrdinalIgnoreCase)))
            {
                throw new ForbiddenAccessException("You do not have a required permission for this operation.");
            }
        }

        return await next();
    }

    private async Task<IReadOnlyList<string>> GetEffectivePermissionsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var cached = await _permissionCache.GetPermissionsAsync(userId, cancellationToken);
        if (cached.Count > 0)
        {
            return cached;
        }

        // Cache miss/empty: fall back to authoritative effective permissions and repopulate cache.
        // This preserves security (DB is source of truth) and avoids denying valid users after invalidation.
        var effective = await _permissions.GetEffectivePermissionsAsync(userId, cancellationToken);
        await _permissionCache.SetAsync(
            userId,
            effective,
            _permissionCacheOptions.GetPermissionCacheTtl(),
            cancellationToken);

        return effective;
    }

    private static string[] Split(string value) =>
        value.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}