namespace MedRepTracking.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

/// <summary>
/// Used by `dotnet ef` at design time. Runtime connections come from configuration;
/// design-time tooling requires an explicit SQL Server connection string via
/// ConnectionStrings__DefaultConnection. No LocalDB/local fallback is allowed.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings__DefaultConnection must be set for EF design-time commands. " +
                "LocalDB fallback is disabled.");
        }

        if (connectionString.Contains("(localdb)", StringComparison.OrdinalIgnoreCase) ||
            connectionString.Contains("\\MSSQLLocalDB", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "LocalDB connection strings are not allowed for EF design-time commands in this workflow.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}