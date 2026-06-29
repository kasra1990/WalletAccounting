using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Domain.Wallets;

internal interface IWalletRepository
{
    Task AddAsync(WalletAggregate wallet, CancellationToken cancellationToken);
    Task<WalletAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> ExistsByUserAndCurrencyIdAsync(Guid userId, string currencyCode, CancellationToken cancellationToken);
}