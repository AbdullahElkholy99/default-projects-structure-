namespace MedRepTracking.Infrastructure.Data.Seed;

using MedRepTracking.Entities.Models.Permissions;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Syncs the static permission catalog (<see cref="Permissions.All()"/>) into the Permissions
/// table. Idempotent: only missing rows are inserted; the unique index on Name makes reruns harmless.
/// </summary>
public sealed class PermissionSeeder : IDataSeeder
{
    private readonly AppDbContext _db;

    public PermissionSeeder(AppDbContext db) => _db = db;

    public int Order => 10;

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await _db.Permissions
            .AsNoTracking()
            .Select(permission => permission.Name)
            .ToHashSetAsync(cancellationToken);

        var missing = Permissions.All()
            .Where(name => !existing.Contains(name))
            .Select(name => new Permission
            {
                Name = name,
                Group = name[..name.IndexOf('.')],
            })
            .ToList();

        if (missing.Count > 0)
        {
            _db.Permissions.AddRange(missing);
            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}