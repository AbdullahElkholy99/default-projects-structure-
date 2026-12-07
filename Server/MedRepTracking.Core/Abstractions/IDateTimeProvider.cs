namespace MedRepTracking.Core.Abstractions;

public interface IDateTimeProvider
{
    DateTimeOffset UtcNow { get; }
}