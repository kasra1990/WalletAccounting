namespace SharedKernel.Application.Abstractions.Mediator;

/// <summary>Defines the application operation that handles a request and produces its response.</summary>
/// <typeparam name="TRequest">The request type this handler processes.</typeparam>
/// <typeparam name="TResponse">The response type returned by the handler.</typeparam>
public interface IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>Processes the request and observes cancellation while performing asynchronous work.</summary>
    /// <param name="request">The message containing the operation's input.</param>
    /// <param name="cancellationToken">Signals that the caller no longer needs the operation to continue.</param>
    /// <returns>The response produced by the handler.</returns>
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
