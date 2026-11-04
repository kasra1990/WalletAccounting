using SharedKernel.Domain.Results;

namespace SharedKernel.Application.Abstractions.Mediator;

/// <summary>Specializes the request-handler contract for commands without a success payload.</summary>
/// <typeparam name="TCommand">The command type handled by the implementation.</typeparam>
public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand
{
}

/// <summary>Specializes the request-handler contract for commands that return a success payload.</summary>
/// <typeparam name="TCommand">The command type handled by the implementation.</typeparam>
/// <typeparam name="TResponse">The payload type returned on success.</typeparam>
public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse>
{
}
