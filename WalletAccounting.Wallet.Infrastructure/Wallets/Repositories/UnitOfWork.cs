using Framework.Infrastructure.Abstraction;

namespace WalletAccounting.Wallet.Infrastructure.Wallets.Repositories;

internal sealed class UnitOfWork(WalletDbContext context) : IUnitOfWork
{
    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}