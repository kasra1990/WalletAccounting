namespace Framework.Infrastructure.Abstraction;

public interface IUnitOfWork
{
    Task CommitAsync(CancellationToken cancellationToken = default);
}
