using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Domain.Wallets;

internal interface IWalletRepository
{
    Task AddAsync(WalletAggregate wallet, CancellationToken cancellationToken = default);
    Task<WalletAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<WalletAggregate?> GetByUserIdAndCurrencyAsync(Guid userId, string currencyCode, CancellationToken cancellationToken = default);
    Task<bool> ExistsByUserAndCurrencyIdAsync(Guid userId, string currencyCode, CancellationToken cancellationToken);
    void Update(WalletAggregate wallet);

}