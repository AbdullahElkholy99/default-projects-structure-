namespace MedRepTracking.Core.Abstractions;

/// <summary>
/// Provides the configured business timezone and conversions between UTC instants and
/// business-local calendar boundaries. The application business timezone is Egypt (Africa/Cairo).
/// </summary>
public interface IBusinessTimeZoneProvider
{
    /// <summary>Resolved Egypt/Cairo timezone (IANA preferred, Windows fallback).</summary>
    TimeZoneInfo TimeZone { get; }

    /// <summary>Converts a UTC instant to the business-local date.</summary>
    DateOnly GetLocalDate(DateTimeOffset utcInstant);

    /// <summary>
    /// Returns the UTC instant corresponding to local midnight at the start of <paramref name="localDate"/>
    /// in the business timezone.
    /// </summary>
    DateTime GetUtcStartOfDay(DateOnly localDate);

    /// <summary>
    /// Returns the exclusive UTC upper bound for <paramref name="localDate"/> (local midnight of the
    /// following day). This correctly spans DST transitions where a local day is not 24 hours.
    /// </summary>
    DateTime GetUtcEndOfDayExclusive(DateOnly localDate);
}
