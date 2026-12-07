namespace MedRepTracking.Core.Abstractions;

/// <summary>
/// Resolves display names for plan reviewers.
/// Reviewer identifiers stored on plan reviews are ApplicationUser.Id values, not Manager.Id
/// values; this abstraction deliberately accepts ApplicationUser.Id only.
/// Missing, soft-deleted, or unnamed users resolve to <see langword="null"/> so callers can
/// degrade gracefully instead of rendering raw identifiers.
/// </summary>
public interface IReviewerDisplayNameResolver
{
    Task<string?> ResolveAsync(Guid? reviewerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<Guid, string?>> ResolveManyAsync(
        IEnumerable<Guid?> reviewerIds,
        CancellationToken cancellationToken = default);
}
