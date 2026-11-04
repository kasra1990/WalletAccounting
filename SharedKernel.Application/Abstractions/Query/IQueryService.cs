namespace SharedKernel.Application.Abstractions.Query;


/// <summary>Defines reusable filtering and searching operations for a read-model type.</summary>
/// <typeparam name="TReadModel">The shape of the data returned by the query service.</typeparam>
public interface IQueryService<TReadModel>
{
    /// <summary>Filters read models and returns the requested page plus the total matching count.</summary>
    /// <param name="data">Filter, sort, and optional pagination settings.</param>
    Task<PagedList<TReadModel>> FilterAsync(FilterData data);

    /// <summary>Searches read models and returns the requested page plus the total matching count.</summary>
    /// <param name="data">Search text, sort, and pagination settings.</param>
    Task<PagedList<TReadModel>> SearchAsync(SearchData data);
}
