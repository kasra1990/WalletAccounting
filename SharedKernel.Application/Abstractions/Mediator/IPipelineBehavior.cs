namespace SharedKernel.Application.Abstractions.Mediator;

/// <summary>Defines a reusable step that wraps request handling for cross-cutting work.</summary>
/// <typeparam name="TRequest">The request type passing through the behavior.</typeparam>
/// <typeparam name="TResponse">The response type returned by the request handler.</typeparam>
public interface IPipelineBehavior<TRequest, TResponse>
{
    /// <summary>Runs behavior logic and invokes the next pipeline step when processing should continue.</summary>
    /// <param name="request">The request being processed.</param>
    /// <param name="cancellationToken">Signals that the caller has canceled processing.</param>
    /// <param name="next">The next behavior or final handler in the pipeline.</param>
    /// <returns>The response produced by the remaining pipeline.</returns>
    Task<TResponse> Handle(
        TRequest request,
        CancellationToken cancellationToken,
        Func<Task<TResponse>> next);
}
