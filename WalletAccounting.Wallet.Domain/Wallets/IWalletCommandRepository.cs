using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Domain.Wallets;

internal interface IWalletCommandRepository
{
    Task AddAsync(WalletAggregate wallet, CancellationToken cancellationToken = default);
    Task<WalletAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid userId, string currencyCode, CancellationToken cancellationToken);
    void Update(WalletAggregate wallet);

}