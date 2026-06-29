using SharedKernel.Domain.Results;

namespace SharedKernel.Application.Abstractions.Mediator;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}