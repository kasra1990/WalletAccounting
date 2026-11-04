using SharedKernel.Domain.Results;

namespace SharedKernel.Application.Abstractions.Mediator;

/// <summary>Marks a read-only request whose response is a value or a structured error.</summary>
/// <typeparam name="TResponse">The read model type returned when the query succeeds.</typeparam>
public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}
