namespace MedRepTracking.Infrastructure.Repositories;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Entities.Enums;
using MedRepTracking.Entities.Models.Permissions;
using MedRepTracking.Entities.Models.Roles;
using MedRepTracking.Entities.Models.Users;
using MedRepTracking.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public sealed class PermissionRepository : IPermissionRepository
{
    private const string PermissionClaimType = "permission";

    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public PermissionRepository(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public Task<Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Permissions.FirstOrDefaultAsync(permission => permission.Id == id, cancellationToken);

    public Task<Permission?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        _context.Permissions.FirstOrDefaultAsync(permission => permission.Name == name, cancellationToken);

    public async Task<IReadOnlyList<Permission>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Permissions
            .AsNoTracking()
            .OrderBy(permission => permission.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Permission>> GetByRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await _roleManager.FindByIdAsync(roleId.ToString());
        if (role is null)
        {
            return Array.Empty<Permission>();
        }

        var permissionNames = (await _roleManager.GetClaimsAsync(role))
            .Where(claim => claim.Type == PermissionClaimType)
            .Select(claim => claim.Value)
            .Distinct()
            .ToArray();

        return await _context.Permissions
            .Where(permission => permissionNames.Contains(permission.Name))
            .OrderBy(permission => permission.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Permission>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _context.UserPermissions
            .AsNoTracking()
            .Where(userPermission => userPermission.UserId == userId)
            .Select(userPermission => userPermission.Permission)
            .OrderBy(permission => permission.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> GetUserIdsByRoleAsync(Guid roleId, CancellationToken cancellationToken = default) =>
        await _context.UserRoles
            .Where(userRole => userRole.RoleId == roleId)
            .Select(userRole => userRole.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

    /// <summary>Effective permissions = role permissions + direct grants − direct denies.</summary>
    public async Task<IReadOnlyList<string>> GetEffectivePermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return Array.Empty<string>();
        }

        var granted = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var roleName in await _userManager.GetRolesAsync(user))
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role is null)
            {
                continue;
            }

            var roleClaims = await _roleManager.GetClaimsAsync(role);
            foreach (var permissionName in roleClaims
                         .Where(claim => claim.Type == PermissionClaimType)
                         .Select(claim => claim.Value))
            {
                granted.Add(permissionName);
            }
        }

        var direct = await _context.UserPermissions
            .AsNoTracking()
            .Include(userPermission => userPermission.Permission)
            .Where(userPermission => userPermission.UserId == userId)
            .ToListAsync(cancellationToken);

        foreach (var userPermission in direct.Where(permission => permission.Access == PermissionAccess.Allow))
        {
            granted.Add(userPermission.Permission.Name);
        }

        foreach (var userPermission in direct.Where(permission => permission.Access == PermissionAccess.Deny))
        {
            granted.Remove(userPermission.Permission.Name);
        }

        return granted.OrderBy(name => name).ToArray();
    }

    public async Task AddAsync(Permission permission, CancellationToken cancellationToken = default) =>
        await _context.Permissions.AddAsync(permission, cancellationToken);

    public void AddUserPermission(UserPermission userPermission) => _context.UserPermissions.Add(userPermission);

    public void RemoveUserPermission(UserPermission userPermission) => _context.UserPermissions.Remove(userPermission);
}
