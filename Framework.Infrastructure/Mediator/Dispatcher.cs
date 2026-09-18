

using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Abstractions.Mediator;

namespace Framework.Infrastructure.Mediator;

/*
 * This class is a simple dispatcher similar to MediatR that:
   - Finds the appropriate handler
   - Executes the pipeline behaviors
   - Finally calls the handler
 * In fact, it is a small implementation of the Mediator pattern.
 */
public class Dispatcher : IDispatcher
{
    private readonly IServiceProvider _provider;

    public Dispatcher(IServiceProvider provider)
    {
        _provider = provider;
    }

    public Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default
    )
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var requestType = request.GetType();
        var responseType = typeof(TResponse);

        var method = typeof(Dispatcher)
            .GetMethod(
                nameof(InvokeCore),
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic
            )!
            .MakeGenericMethod(requestType, responseType);

        return (Task<TResponse>)method.Invoke(this, [request, cancellationToken])!;
    }

    private Task<TResponse> InvokeCore<TRequest, TResponse>(
        TRequest request,
        CancellationToken cancellationToken
    )
        where TRequest : IRequest<TResponse>
    {
        var handler = _provider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

        Func<Task<TResponse>> next = () => handler.Handle(request, cancellationToken);

        var behaviors = _provider
            .GetServices<IPipelineBehavior<TRequest, TResponse>>()
            .Reverse()
            .ToArray();

        foreach (var behavior in behaviors)
        {
            var current = next;
            next = () => behavior.Handle(request, cancellationToken, current);
        }

        return next();
    }
}
