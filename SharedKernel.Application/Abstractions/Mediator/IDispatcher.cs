namespace SharedKernel.Application.Abstractions.Mediator;

/// <summary>Routes requests to their handlers so callers do not depend on handler discovery or construction.</summary>
public interface IDispatcher
{
    /// <summary>Sends a request through its registered handler and pipeline behaviors.</summary>
    /// <typeparam name="TResponse">The response type declared by the request.</typeparam>
    /// <param name="request">The command or query to execute.</param>
    /// <param name="cancellationToken">Signals that request processing should stop when possible.</param>
    /// <returns>The asynchronous response from the matching handler.</returns>
    Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default);
}
