namespace MedRepTracking.Infrastructure.Data.Seed;

using MedRepTracking.Core.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

/// <summary>
/// Startup database bootstrap: optionally applies pending migrations, then runs the ordered
/// seeders inside a single transaction — but only when the schema is already at the latest
/// migration. Any database unavailability (server down, schema not yet created) is logged as a
/// warning and skipped so the API still boots; seeders are idempotent, so the next healthy
/// startup converges.
/// </summary>
public static class DatabaseSeedExtensions
{
    public static async Task BootstrapDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger(typeof(DatabaseSeedExtensions));

        DatabaseStartupOptions? options = null;
        try
        {
            options = scope.ServiceProvider.GetRequiredService<IOptions<DatabaseStartupOptions>>().Value;
            var environment = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            logger.LogInformation(
                "Database bootstrap starting. Environment={Environment} ApplyMigrationsOnStartup={ApplyMigrations} RunSeedOnStartup={RunSeed}",
                environment.EnvironmentName,
                options.ApplyMigrationsOnStartup,
                options.RunSeedOnStartup);

            if (options.ApplyMigrationsOnStartup)
            {
                if (!environment.IsDevelopment() && !options.AllowNonDevelopmentSeed)
                {
                    throw new InvalidOperationException(
                        "DatabaseStartup.ApplyMigrationsOnStartup is enabled outside Development without DatabaseStartup.AllowNonDevelopmentSeed=true. " +
                        "Use explicit migrations in hosted environments or enable the explicit non-development confirmation only for an isolated environment.");
                }

                logger.LogInformation("Applying pending EF Core migrations at startup (explicitly enabled).");
                await db.Database.MigrateAsync(cancellationToken);
            }

            if (!options.RunSeedOnStartup)
            {
                logger.LogInformation("Skipping database seed: RunSeedOnStartup is disabled.");
                return;
            }

            if (!environment.IsDevelopment() && !options.AllowNonDevelopmentSeed)
            {
                throw new InvalidOperationException(
                    "DatabaseStartup.RunSeedOnStartup is enabled outside Development without DatabaseStartup.AllowNonDevelopmentSeed=true. " +
                    "Seeding must be explicitly confirmed for isolated non-development environments.");
            }

            var pending = await db.Database.GetPendingMigrationsAsync(cancellationToken);
            if (pending.Any())
            {
                logger.LogInformation(
                    "Skipping database seed: {PendingCount} migrations pending (apply them to enable seeding).",
                    pending.Count());

                return;
            }

            var seeders = scope.ServiceProvider
                .GetServices<IDataSeeder>()
                .OrderBy(seeder => seeder.Order)
                .ToList();

            logger.LogInformation("Database seed discovered {SeederCount} seeder(s).", seeders.Count);

            if (seeders.Count == 0)
            {
                logger.LogWarning("Skipping database seed: no IDataSeeder implementations were registered.");
                return;
            }

            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            foreach (var seeder in seeders)
            {
                logger.LogInformation("Running database seeder {Seeder} (Order={Order}).", seeder.GetType().Name, seeder.Order);
                await seeder.SeedAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);

            logger.LogInformation("Database seed completed ({SeederCount} seeders).", seeders.Count);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Migrations/seed are opt-in startup operations. When enabled, failures must be explicit
            // because this workflow can target a production database.
            if (options?.ApplyMigrationsOnStartup == true || options?.RunSeedOnStartup == true)
            {
                logger.LogCritical(exception, "Database bootstrap failed while startup mutations were enabled.");
                throw;
            }

            logger.LogWarning(exception, "Database bootstrap skipped: {Message}", exception.Message);
        }
    }
}