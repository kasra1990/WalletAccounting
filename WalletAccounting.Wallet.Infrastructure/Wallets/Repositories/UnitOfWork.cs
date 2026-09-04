using Framework.Infrastructure.Abstraction;

namespace WalletAccounting.Wallet.Infrastructure.Wallets.Repositories;

internal sealed class UnitOfWork(WalletWriteDbContext context) : IUnitOfWork
{
    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}