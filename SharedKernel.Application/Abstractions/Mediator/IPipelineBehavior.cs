namespace SharedKernel.Application.Abstractions.Mediator;

public interface IPipelineBehavior<TRequest, TResponse>
{
    Task<TResponse> Handle(
        TRequest request,
        CancellationToken cancellationToken,
        Func<TResponse> next);
}