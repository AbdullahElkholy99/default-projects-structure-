namespace MedRepTracking.Infrastructure.Data.Seed;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Options;
using MedRepTracking.Entities.Models.Users;
using MedRepTracking.Entities.Models.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;

/// <summary>
/// Creates the bootstrap administrator from the <c>AdminDefaults</c> configuration section —
/// never hard-coded. Idempotent: no-op when the email is already present. Requires the
/// SuperAdmin role (seeded first) to assign through the central role boundary.
/// </summary>
public sealed class AdminSeeder : IDataSeeder
{
    private readonly AppDbContext _db;
    private readonly IUserRepository _users;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly AdminDefaultsOptions _options;

    public AdminSeeder(
        AppDbContext db,
        IUserRepository users,
        RoleManager<ApplicationRole> roleManager,
        IOptions<AdminDefaultsOptions> options)
    {
        _db = db;
        _users = users;
        _roleManager = roleManager;
        _options = options.Value;
    }

    public int Order => 30;

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.Email)
            || string.IsNullOrWhiteSpace(_options.UserName)
            || string.IsNullOrWhiteSpace(_options.Password))
        {
            return;
        }

        var normalizedEmail = _options.Email.ToUpperInvariant();

        var exists = await _db.Users
            .AsNoTracking()
            .AnyAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);

        if (exists)
        {
            return;
        }

        var superAdmin = await _roleManager.FindByNameAsync(ApplicationRoleNames.SuperAdmin)
            ?? throw new InvalidOperationException(
                $"The '{ApplicationRoleNames.SuperAdmin}' role must be seeded before the bootstrap admin account.");

        var user = new ApplicationUser(
            _options.UserName,
            _options.Email,
            _options.FirstName,
            _options.LastName)
            {
                EmailConfirmed = true,
            };

        var result = await _users.CreateAsync(
            user,
            _options.Password,
            new[] { superAdmin.Name! },
            cancellationToken);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Failed to seed admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
