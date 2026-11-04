using System.Collections.Immutable;

namespace SharedKernel.Application.Abstractions.Query;

/*
 * This class is a model for returning paginated results.
 * When data is retrieved from the database in pages,
 * it holds both the items of the current page and the total number of records.
 */
/// <summary>Returns one page of read models together with the total count needed to build pagination.</summary>
/// <typeparam name="TReadModel">The type of each item in the page.</typeparam>
public sealed class PagedList<TReadModel>
{
    // Keeps a private copy so callers cannot mutate the stored page through the original input sequence.
    private readonly List<TReadModel> _items = [];

    /// <summary>Gets an immutable snapshot of the current page's items.</summary>
    public IReadOnlyList<TReadModel> Items => _items.ToImmutableList();

    /// <summary>Gets the total number of matching records, including records on other pages.</summary>
    public int TotalRecordCount { get; init; }

    /// <summary>Copies the current page and stores the total count of matching records.</summary>
    /// <param name="items">The records included in this page.</param>
    /// <param name="totalRecordCount">The count of all matching records before pagination.</param>
    public PagedList(IEnumerable<TReadModel> items, int totalRecordCount)
    {
        // Copy the incoming sequence so later changes to it do not alter this page.
        _items.AddRange(items);

        TotalRecordCount = totalRecordCount;
    }
}
