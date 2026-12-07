namespace MedRepTracking.Core.Options;

/// <summary>Bootstrap database behavior invoked from Program.cs at startup.</summary>
public sealed class DatabaseStartupOptions
{
    /// <summary>
    /// When <c>true</c>, executes pending EF migrations on startup. Keep <c>false</c> to
    /// apply migrations explicitly via <c>dotnet ef database update</c>.
    /// </summary>
    public bool ApplyMigrationsOnStartup { get; set; }

    /// <summary>Runs the idempotent seeders (permission catalog, system roles, bootstrap admin).</summary>
    public bool RunSeedOnStartup { get; set; }

    /// <summary>
    /// Explicit confirmation required to run seeders outside Development. This prevents accidental
    /// bootstrap seeding in hosted/shared environments.
    /// </summary>
    public bool AllowNonDevelopmentSeed { get; set; }
}