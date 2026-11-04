namespace Framework.Infrastructure.Abstraction;

/// <summary>Defines the commit boundary used to persist a group of related data changes together.</summary>
public interface IUnitOfWork
{
    /// <summary>Persists pending changes and allows the caller to cancel the asynchronous save.</summary>
    /// <param name="cancellationToken">Signals that the save should stop when cancellation is supported.</param>
    /// <returns>A task that completes when the changes have been committed.</returns>
    Task CommitAsync(CancellationToken cancellationToken = default);
}
