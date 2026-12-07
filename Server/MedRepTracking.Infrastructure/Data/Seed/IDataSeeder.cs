namespace MedRepTracking.Infrastructure.Data.Seed;

/// <summary>
/// Idempotent data bootstrapper, executed in <see cref="Order"/> once the schema is at the
/// latest migration. Seeders must be safe to run repeatedly.
/// </summary>
public interface IDataSeeder
{
    /// <summary>Relative execution order (ascending).</summary>
    int Order { get; }

    Task SeedAsync(CancellationToken cancellationToken = default);
}