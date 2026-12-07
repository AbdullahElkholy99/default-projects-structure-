namespace MedRepTracking.Core.Options;

public sealed class RateLimitOptions
{
    public int PermitLimit { get; set; } = 10;

    public int WindowSeconds { get; set; } = 60;

    public int QueueLimit { get; set; } = 0;

    // Page views are high-frequency but bounded. A separate, larger policy prevents a
    // navigation burst from exhausting the much smaller login/refresh allowance.

}
