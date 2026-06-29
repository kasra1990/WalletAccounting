using SharedKernel.Domain.Results;

namespace SharedKernel.Application.Abstractions.Mediator;

public interface ICommand : IRequest<Result>
{
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}