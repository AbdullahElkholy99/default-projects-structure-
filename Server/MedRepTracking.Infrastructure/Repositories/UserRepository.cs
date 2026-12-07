namespace MedRepTracking.Infrastructure.Repositories;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Enums;
using MedRepTracking.Entities.Models.Roles;
using MedRepTracking.Entities.Models.Users;
using MedRepTracking.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public UserRepository(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.Users.IgnoreQueryFilters().Include(u => u.UserPermissions).ThenInclude(up => up.Permission)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => GetByNormalizedEmailAsync(email.ToUpperInvariant(), cancellationToken);

    public Task<ApplicationUser?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
        => _context.Users.IgnoreQueryFilters().Include(u => u.UserPermissions).ThenInclude(up => up.Permission)
            .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);

    public Task<ApplicationUser?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        => _context.Users.IgnoreQueryFilters().Include(u => u.UserPermissions).ThenInclude(up => up.Permission)
            .FirstOrDefaultAsync(u => u.NormalizedUserName == userName.ToUpperInvariant(), cancellationToken);

    public async Task<ApplicationUser?> GetByExternalLoginAsync(string provider, string providerKey, CancellationToken cancellationToken = default)
        => await _userManager.FindByLoginAsync(provider, providerKey);

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await _context.Users.IgnoreQueryFilters().AnyAsync(u => u.NormalizedEmail == email.ToUpperInvariant(), cancellationToken);

    public async Task<bool> ExistsByUserNameAsync(string userName, CancellationToken cancellationToken = default)
        => await _context.Users.IgnoreQueryFilters().AnyAsync(u => u.NormalizedUserName == userName.ToUpperInvariant(), cancellationToken);

    public async Task<PagedResult<ApplicationUser>> GetPageAsync(int pageNumber, int pageSize, string? search, UserStatus? status, string? role = null, CancellationToken cancellationToken = default)
    {
        IQueryable<ApplicationUser> query = _context.Users.IgnoreQueryFilters().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(u => (u.UserName ?? "").Contains(s) || (u.Email ?? "").Contains(s) || (u.FirstName ?? "").Contains(s) || (u.LastName ?? "").Contains(s));
        }
        if (status.HasValue) query = query.Where(u => u.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(role))
        {
            var normalizedRole = role.Trim().ToUpperInvariant();
            query = query.Where(u => _context.UserRoles.Any(ur => ur.UserId == u.Id && _context.Roles.Any(r => r.Id == ur.RoleId && r.NormalizedName == normalizedRole)));
        }
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(u => u.CreatedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return PagedResult<ApplicationUser>.Create(items, total, pageNumber, pageSize);
    }

    public async Task<IdentityResult> CreateAsync(ApplicationUser user, string password, IEnumerable<string> roleNames, CancellationToken cancellationToken = default)
    {
        var roles = (roleNames ?? Array.Empty<string>()).Where(r => !string.IsNullOrWhiteSpace(r)).Select(r => r.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (roles.Count != 1)
            return IdentityResult.Failed(new IdentityError { Code = "RoleRequired", Description = "Exactly one role must be assigned." });

        var roleName = roles[0];
        var role = await _roleManager.FindByNameAsync(roleName);
        if (role is null)
            return IdentityResult.Failed(new IdentityError { Code = "RoleNotFound", Description = $"Role '{roleName}' was not found." });

        var create = await _userManager.CreateAsync(user, password);
        if (!create.Succeeded) return create;

        var addRole = await _userManager.AddToRoleAsync(user, role.Name!);
        if (!addRole.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return addRole;
        }
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string newPassword, CancellationToken cancellationToken = default)
    {
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        return await _userManager.ResetPasswordAsync(user, token, newPassword);
    }

    public Task UpdateSecurityStampAsync(ApplicationUser user, CancellationToken cancellationToken = default)
        => _userManager.UpdateSecurityStampAsync(user);

    public async Task<IReadOnlyList<string>> GetRoleNamesAsync(ApplicationUser user, CancellationToken cancellationToken = default)
        => (await _userManager.GetRolesAsync(user)).ToList();

    public async Task<IReadOnlyList<ApplicationRole>> GetRolesAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        var names = await _userManager.GetRolesAsync(user);
        if (names.Count == 0) return Array.Empty<ApplicationRole>();
        return await _context.Roles.Where(r => names.Contains(r.Name!)).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, IReadOnlyList<string>>> GetRoleNamesForUsersAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default)
    {
        var ids = userIds.Distinct().ToList();
        if (ids.Count == 0) return new Dictionary<Guid, IReadOnlyList<string>>();
        var pairs = await (from ur in _context.UserRoles
                           join r in _context.Roles on ur.RoleId equals r.Id
                           where ids.Contains(ur.UserId) && r.Name != null
                           select new { ur.UserId, RoleName = r.Name! }).ToListAsync(cancellationToken);
        return pairs.GroupBy(x => x.UserId).ToDictionary(g => g.Key, g => (IReadOnlyList<string>)g.Select(x => x.RoleName).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList());
    }

    public async Task<int> CountActiveUsersInRoleAsync(string roleName, bool lockForUpdate = false, CancellationToken cancellationToken = default)
    {
        var normalizedRole = roleName.ToUpperInvariant();

        // For SQL Server, serialize "last active role member" checks inside the current transaction.
        // This prevents concurrent mutations from both observing the same eligible count.
        if (lockForUpdate && _context.Database.IsRelational())
        {
            var resource = $"role-guard:{normalizedRole}";
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"DECLARE @result int; EXEC @result = sp_getapplock @Resource = {resource}, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000; IF (@result < 0) THROW 50001, 'Could not acquire role guard lock.', 1;",
                cancellationToken);
        }

        return await (from u in _context.Users
                      join ur in _context.UserRoles on u.Id equals ur.UserId
                      join r in _context.Roles on ur.RoleId equals r.Id
                      where !u.IsDeleted && u.Status == UserStatus.Active && r.NormalizedName == normalizedRole && (u.LockoutEnd == null || u.LockoutEnd <= DateTimeOffset.UtcNow)
                      select u.Id).Distinct().CountAsync(cancellationToken);
    }

    public async Task SetRolesAsync(ApplicationUser user, IEnumerable<string> roleNames, CancellationToken cancellationToken = default)
    {
        var roles = (roleNames ?? Array.Empty<string>()).Where(r => !string.IsNullOrWhiteSpace(r)).Select(r => r.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (roles.Count != 1) throw new InvalidOperationException("Exactly one role must be assigned.");
        var role = await _roleManager.FindByNameAsync(roles[0]) ?? throw new InvalidOperationException("Role not found.");
        var current = await _userManager.GetRolesAsync(user);
        var toRemove = current.Where(r => !string.Equals(r, role.Name, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (toRemove.Length > 0)
        {
            var remove = await _userManager.RemoveFromRolesAsync(user, toRemove);
            if (!remove.Succeeded) throw new InvalidOperationException(string.Join("; ", remove.Errors.Select(e => e.Description)));
        }
        if (!current.Contains(role.Name!, StringComparer.OrdinalIgnoreCase))
        {
            var add = await _userManager.AddToRoleAsync(user, role.Name!);
            if (!add.Succeeded) throw new InvalidOperationException(string.Join("; ", add.Errors.Select(e => e.Description)));
        }
    }

    public async Task AddToRoleAsync(ApplicationUser user, string roleName, CancellationToken cancellationToken = default)
    {
        var role = await _roleManager.FindByNameAsync(roleName) ?? throw new InvalidOperationException("Role not found.");
        var current = await _userManager.GetRolesAsync(user);
        if (current.Count > 0) return;
        var add = await _userManager.AddToRoleAsync(user, role.Name!);
        if (!add.Succeeded) throw new InvalidOperationException(string.Join("; ", add.Errors.Select(e => e.Description)));
    }

    public async Task AddExternalLoginAsync(ApplicationUser user, string provider, string providerKey, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.AddLoginAsync(user, new UserLoginInfo(provider, providerKey, provider));
        if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
    }

    public async Task ReloadAsync(ApplicationUser user, CancellationToken cancellationToken = default)
        => await _context.Entry(user).ReloadAsync(cancellationToken);

    public void Update(ApplicationUser user) => _context.Users.Update(user);

    public void Remove(ApplicationUser user) => _context.Users.Remove(user);
}


