using Framework.Infrastructure.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace Framework.Infrastructure.Data;

/// <summary>Implements the unit-of-work contract by saving changes tracked by one EF Core context.</summary>
/// <param name="dbContext">The context whose pending entity changes are committed.</param>
internal class EfUnitOfWork(DbContext dbContext) : IUnitOfWork
{
    /// <summary>Calls EF Core to persist every pending change in the injected context.</summary>
    /// <param name="cancellationToken">Signals that the database save should be canceled when possible.</param>
    /// <returns>A task that completes after EF Core finishes saving.</returns>
    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
