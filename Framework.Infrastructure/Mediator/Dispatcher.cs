

using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Abstractions.Mediator;

namespace Framework.Infrastructure.Mediator;

/// <summary>Finds the registered handler for each request and runs it through matching pipeline behaviors.</summary>
/// <param name="provider">The dependency-injection provider used to resolve handlers and behaviors.</param>
public class Dispatcher(IServiceProvider provider) : IDispatcher
{
    /// <summary>Validates and dispatches a request using its runtime type and declared response type.</summary>
    /// <typeparam name="TResponse">The response type declared by the request.</typeparam>
    /// <param name="request">The command or query to route to a handler.</param>
    /// <param name="cancellationToken">Signals that request processing should stop when possible.</param>
    /// <returns>The asynchronous response from the handler pipeline.</returns>
    public Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        // The concrete request type selects the exact registered handler interface.
        var requestType = request.GetType();
        // The generic response type completes the handler interface used for resolution.
        var responseType = typeof(TResponse);

        // Close InvokeCore over the runtime request and declared response types without exposing reflection to callers.
        var method = typeof(Dispatcher)
            .GetMethod(
                nameof(InvokeCore),
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic
            )!
            .MakeGenericMethod(requestType, responseType);

        return (Task<TResponse>)method.Invoke(this, [request, cancellationToken])!;
    }

    /// <summary>Resolves the typed handler, wraps it with behaviors, and executes the resulting pipeline.</summary>
    /// <typeparam name="TRequest">The concrete request type handled by this pipeline.</typeparam>
    /// <typeparam name="TResponse">The response type produced by the pipeline.</typeparam>
    /// <param name="request">The request passed to every behavior and the final handler.</param>
    /// <param name="cancellationToken">The cancellation signal passed through the entire pipeline.</param>
    /// <returns>The task returned by the outermost behavior or handler.</returns>
    private Task<TResponse> InvokeCore<TRequest, TResponse>(
        TRequest request,
        CancellationToken cancellationToken
    )
        where TRequest : IRequest<TResponse>
    {
        // Resolve the one handler registered for this request/response pair; fail early if registration is missing.
        var handler = provider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

        // Use the handler as the terminal step that every behavior eventually calls.
        Func<Task<TResponse>> next = () => handler.Handle(request, cancellationToken);

        // Reverse registration order while wrapping so the first registered behavior executes outermost.
        var behaviors = provider
            .GetServices<IPipelineBehavior<TRequest, TResponse>>()
            .Reverse()
            .ToArray();

        // Each behavior becomes an outer layer around the handler and earlier layers.
        foreach (var behavior in behaviors)
        {
            // Capture the current chain so this behavior can invoke the previously built inner chain.
            var current = next;
            // Make this behavior the new outermost step in the pipeline.
            next = () => behavior.Handle(request, cancellationToken, current);
        }

        return next();
    }
}
