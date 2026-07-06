namespace SharedKernel.Application.Abstractions.Query;


public interface IQueryService<TReadModel>
{
    Task<PagedList<TReadModel>> FilterAsync(FilterData data);
    Task<PagedList<TReadModel>> SearchAsync(SearchData data);
}
