using Framework.Infrastructure.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace Framework.Infrastructure.Data;

internal class EfUnitOfWork(DbContext dbContext) : IUnitOfWork
{
    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
