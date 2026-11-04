using SharedKernel.Domain.Results;

namespace SharedKernel.Application.Abstractions.Mediator;

/// <summary>Specializes the request-handler contract for read-only queries.</summary>
/// <typeparam name="TQuery">The query type handled by the implementation.</typeparam>
/// <typeparam name="TResponse">The read model type returned when the query succeeds.</typeparam>
public interface IQueryHandler<TQuery, TResponse> :
    IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>
{
}
