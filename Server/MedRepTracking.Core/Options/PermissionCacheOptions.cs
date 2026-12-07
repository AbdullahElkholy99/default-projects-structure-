namespace MedRepTracking.Core.Options;

public sealed class PermissionCacheOptions
{
    public const string SectionName = "PermissionCache";
    public const int DefaultMaxEntries = 10_000;
    private const int DefaultTtlMinutes = 5;

    /// <summary>
    /// Prefix preserved from the previous Redis-backed cache key structure.
    /// </summary>
    public string InstanceName { get; set; } = "MedRepTrackingProject:";

    public int PermissionCacheTtlMinutes { get; set; } = DefaultTtlMinutes;

    /// <summary>
    /// Maximum number of cached user permission entries. Protects the process from unbounded
    /// in-memory growth; evicted entries simply fall back to the authoritative SQL lookup.
    /// All entries are process-local and lost on application restart.
    /// </summary>
    public int MaxEntries { get; set; } = DefaultMaxEntries;

    public TimeSpan GetPermissionCacheTtl() =>
        TimeSpan.FromMinutes(PermissionCacheTtlMinutes > 0 ? PermissionCacheTtlMinutes : DefaultTtlMinutes);

    public int GetMaxEntries() =>
        MaxEntries > 0 ? MaxEntries : DefaultMaxEntries;
}
