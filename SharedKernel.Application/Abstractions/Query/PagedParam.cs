namespace SharedKernel.Application.Abstractions.Query;

public record PagedParam
{
    private const int DefaultPageNumber = 1;
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100; 

    private int? _pageNumber = DefaultPageNumber;
    private int? _pageSize = DefaultPageSize;

    public int? PageNumber
    {
        get => _pageNumber;
        init => _pageNumber = value switch
        {
            <= 0 => DefaultPageNumber,
            null => DefaultPageNumber,
            _ => DefaultPageNumber
        };
    }

    public int? PageSize
    {
        get => _pageSize;
        init => _pageSize = value switch
        {
            <= 0 => DefaultPageSize,
            null => DefaultPageSize,
            > MaxPageSize => MaxPageSize,
            _ => value
        };
    }
}