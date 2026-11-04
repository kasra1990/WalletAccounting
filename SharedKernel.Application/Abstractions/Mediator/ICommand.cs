using SharedKernel.Domain.Results;

namespace SharedKernel.Application.Abstractions.Mediator;

/// <summary>Marks a request that changes application state and returns only success or failure.</summary>
public interface ICommand : IRequest<Result>
{
}

/// <summary>Marks a state-changing request that returns a value on success.</summary>
/// <typeparam name="TResponse">The value type returned when the command succeeds.</typeparam>
public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}
