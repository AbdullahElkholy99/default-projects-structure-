namespace MedRepTracking.Infrastructure.Repositories;

using System.Security.Claims;
using MedRepTracking.Core.Abstractions;
using MedRepTracking.Entities.Models.Roles;
using MedRepTracking.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public sealed class RoleRepository : IRoleRepository
{
    private const string PermissionClaimType = "permission";

    private readonly AppDbContext _context;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public RoleRepository(AppDbContext context, RoleManager<ApplicationRole> roleManager)
    {
        _context = context;
        _roleManager = roleManager;
    }

    public Task<ApplicationRole?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _roleManager.FindByIdAsync(id.ToString());

    public Task<ApplicationRole?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
        _roleManager.FindByNameAsync(name);

    public async Task<IReadOnlyList<ApplicationRole>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _roleManager.Roles.ToListAsync(cancellationToken);

    public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default) =>
        _roleManager.RoleExistsAsync(name);

    public Task<bool> IsInUseAsync(Guid roleId, CancellationToken cancellationToken = default) =>
        _context.UserRoles.AnyAsync(userRole => userRole.RoleId == roleId, cancellationToken);

    public async Task AddAsync(ApplicationRole role, CancellationToken cancellationToken = default)
    {
        var result = await _roleManager.CreateAsync(role);
        EnsureSucceeded(result);
    }

    public void Update(ApplicationRole role)
    {
        var result = _roleManager.UpdateAsync(role).GetAwaiter().GetResult();
        EnsureSucceeded(result);
    }

    public void Remove(ApplicationRole role)
    {
        var result = _roleManager.DeleteAsync(role).GetAwaiter().GetResult();
        EnsureSucceeded(result);
    }

    public async Task<IReadOnlyList<string>> GetPermissionsByRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var role = await _roleManager.FindByIdAsync(roleId.ToString());
        if (role is null)
        {
            return Array.Empty<string>();
        }

        var claims = await _roleManager.GetClaimsAsync(role);
        return claims
            .Where(claim => claim.Type == PermissionClaimType)
            .Select(claim => claim.Value)
            .Distinct()
            .OrderBy(name => name)
            .ToArray();
    }

    public async Task SetPermissionsAsync(
        Guid roleId,
        IEnumerable<string> permissionNames,
        CancellationToken cancellationToken = default)
    {
        var role = await _roleManager.FindByIdAsync(roleId.ToString());
        if (role is null)
        {
            return;
        }

        var desired = permissionNames.Distinct(StringComparer.OrdinalIgnoreCase).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var existingClaims = (await _roleManager.GetClaimsAsync(role))
            .Where(claim => claim.Type == PermissionClaimType)
            .ToList();

        foreach (var claim in existingClaims.Where(claim => !desired.Contains(claim.Value)))
        {
            EnsureSucceeded(await _roleManager.RemoveClaimAsync(role, claim));
        }

        var existingNames = existingClaims.Select(claim => claim.Value).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var permissionName in desired.Where(name => !existingNames.Contains(name)))
        {
            EnsureSucceeded(await _roleManager.AddClaimAsync(role, new Claim(PermissionClaimType, permissionName)));
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
        }
    }
}
