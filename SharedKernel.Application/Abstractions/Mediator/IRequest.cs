namespace SharedKernel.Application.Abstractions.Mediator;

/// <summary>Marks a message as a request and declares the type its handler must return.</summary>
/// <typeparam name="TResponse">The response type associated with the request.</typeparam>
public interface IRequest<TResponse>
{
}
