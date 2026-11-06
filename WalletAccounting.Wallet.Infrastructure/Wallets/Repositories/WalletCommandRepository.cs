using Microsoft.EntityFrameworkCore;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets;
using WalletAccounting.Wallet.Domain.Wallets.Entities;
using WalletAccounting.Wallet.Domain.Wallets.Errors;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Infrastructure.Wallets.Repositories;

internal sealed class WalletCommandRepository(WalletWriteDbContext writeDbContext):IWalletCommandRepository
{
    public async Task AddAsync(WalletAggregate wallet, CancellationToken cancellationToken = default)
    {
        await writeDbContext.Wallets.AddAsync(wallet, cancellationToken);
    }

    public async Task<WalletAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await writeDbContext.Wallets
            .Include(x => x.Transactions)
            .Include(x => x.Holds)
            .FirstOrDefaultAsync(
                x => x.Id.Value == id,
                cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid userId, string currencyCode, CancellationToken cancellationToken)
    {
        var normalizedCurrency =
            currencyCode.Trim().ToUpperInvariant();
        var currency = CurrencyCode.FromCode(normalizedCurrency).Value;
        return await writeDbContext.Wallets
            .AnyAsync(
                x =>
                    x.UserId == userId &&
                    x.AvailableBalance.CurrencyCode == currency,
                cancellationToken);
    }

    public void Update(WalletAggregate wallet)
    {
        writeDbContext.Wallets.Update(wallet);
    }
}