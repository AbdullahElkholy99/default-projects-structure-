using MedRepTracking.Core.Abstractions;

namespace MedRepTracking.Infrastructure.Services;

/// <summary>
/// Egypt business timezone (Africa/Cairo). Resolves IANA on Linux/ICU hosts and falls back to the
/// Windows timezone id where necessary. Fixed offsets are intentionally not used.
/// </summary>
public sealed class BusinessTimeZoneProvider : IBusinessTimeZoneProvider
{
    private static readonly Lazy<TimeZoneInfo> CairoZone = new(ResolveCairoTimeZone);

    public TimeZoneInfo TimeZone => CairoZone.Value;

    public DateOnly GetLocalDate(DateTimeOffset utcInstant)
    {
        var local = TimeZoneInfo.ConvertTime(utcInstant, TimeZone);
        return DateOnly.FromDateTime(local.DateTime);
    }

    public DateTime GetUtcStartOfDay(DateOnly localDate)
    {
        var localMidnight = localDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);

        if (TimeZone.IsInvalidTime(localMidnight))
        {
            // Spring-forward gap (e.g. clocks jump forward at midnight): the local day starts at
            // the first valid instant after the skipped period.
            localMidnight = localMidnight.AddHours(1);
            while (TimeZone.IsInvalidTime(localMidnight))
            {
                localMidnight = localMidnight.AddMinutes(1);
            }

            return TimeZoneInfo.ConvertTimeToUtc(localMidnight, TimeZone);
        }

        if (TimeZone.IsAmbiguousTime(localMidnight))
        {
            // Fall-back overlap at midnight: choose the first chronological occurrence of this
            // local wall-clock time (larger offset => earlier UTC instant).
            var offset = TimeZone.GetAmbiguousTimeOffsets(localMidnight).Max();
            return new DateTimeOffset(localMidnight, offset).UtcDateTime;
        }

        return TimeZoneInfo.ConvertTimeToUtc(localMidnight, TimeZone);
    }

    public DateTime GetUtcEndOfDayExclusive(DateOnly localDate) =>
        GetUtcStartOfDay(localDate.AddDays(1));

    private static TimeZoneInfo ResolveCairoTimeZone()
    {
        // Prefer IANA id (works on Linux and on Windows with ICU/.NET timezone support).
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");
        }
        catch (TimeZoneNotFoundException)
        {
            // Windows hosts may only expose the Windows timezone id.
        }
        catch (InvalidTimeZoneException)
        {
        }

        return TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
    }
}
