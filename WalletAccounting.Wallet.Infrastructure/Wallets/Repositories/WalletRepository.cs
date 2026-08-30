using WalletAccounting.Wallet.Domain.Wallets;
using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Infrastructure.Wallets.Repositories;

internal sealed class WalletRepository:IWalletRepository
{
    public Task AddAsync(WalletAggregate wallet, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<WalletAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<WalletAggregate?> GetByUserIdAndCurrencyAsync(Guid userId, string currencyCode, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsByUserAndCurrencyIdAsync(Guid userId, string currencyCode, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public void Update(WalletAggregate wallet)
    {
        throw new NotImplementedException();
    }
}