using System.Collections.Immutable;

namespace SharedKernel.Application.Abstractions.Query;

/*
 * This class is a model for returning paginated results.
 * When data is retrieved from the database in pages,
 * it holds both the items of the current page and the total number of records.
 */
public sealed class PagedList<TReadModel>
{
    private readonly List<TReadModel> _items = [];
    public IReadOnlyList<TReadModel> Items => _items.ToImmutableList();
    public int TotalRecordCount { get; init; }

    public PagedList(IEnumerable<TReadModel> items, int totalRecordCount)
    {
        _items.AddRange(items);

        TotalRecordCount = totalRecordCount;
    }
}
