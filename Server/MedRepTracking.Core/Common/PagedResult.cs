namespace MedRepTracking.Core.Common;

public sealed record PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();

    public int PageNumber { get; init; }

    public int PageSize { get; init; }

    public int TotalCount { get; init; }

    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasNextPage => PageNumber < TotalPages;

    public static PagedResult<T> Create(IEnumerable<T> items, int totalCount, int pageNumber, int pageSize) => new()
    {
        Items = items.ToList(),
        PageNumber = pageNumber,
        PageSize = pageSize,
        TotalCount = totalCount,
    };

    public static PagedResult<T> Empty(int pageNumber, int pageSize) =>
        Create(Array.Empty<T>(), 0, pageNumber, pageSize);
}