namespace MedRepTracking.Core.Common;

public record PaginationParams
{
    public const int MaxPageSize = 100;

    public const int DefaultPageSize = 20;

    private int _pageNumber = 1;

    private int _pageSize = DefaultPageSize;

    public int PageNumber
    {
        get => _pageNumber;
        init => _pageNumber = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }
}