namespace MedRepTracking.Entities.Common;

/// <summary>
/// Marker interface for entities that have audit fields.
/// </summary>
public interface IAuditable
{
    Guid? CreatedBy { get; set; }
    DateTimeOffset CreatedAt { get; set; }
    Guid? UpdatedBy { get; set; }
    DateTimeOffset? UpdatedAt { get; set; }
}