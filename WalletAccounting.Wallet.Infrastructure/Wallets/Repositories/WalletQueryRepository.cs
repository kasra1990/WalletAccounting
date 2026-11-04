using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Abstractions.Query;
using WalletAccounting.Wallet.Application.Contract.Wallets;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;
using WalletAccounting.Wallet.Domain.Wallets.Enums;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Infrastructure.Wallets.Repositories;

internal sealed class WalletQueryRepository(WalletReadDbContext readDbContext):IWalletQueryRepository
{
    public async Task<WalletBalanceResponse?> GetBalanceAsync(Guid walletId, CancellationToken cancellationToken = default)
    {
        var currentWalletId = WalletId.Create(walletId); 
        var result =  await readDbContext.Wallets
            .Where(x => x.Id == currentWalletId.Value)
            .Select(x => new WalletBalanceResponse(
                x.Id.Value,
                x.UserId,
                x.AvailableBalance.Amount,
                x.HeldBalance.Amount,
                x.TotalBalance.Amount,
                x.AvailableBalance.CurrencyCode.Value,
                x.Status.ToString()))
            .FirstOrDefaultAsync(cancellationToken);
        return result;
    }

    public async Task<PagedList<WalletTransactionResponse>> GetTransactionsAsync(Guid walletId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        
        var currentWalletId = WalletId.Create(walletId); 
        var query = readDbContext.WalletTransactions
            .Where(x => x.WalletId == currentWalletId.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.OccurredOnUtc)
            .ThenByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new WalletTransactionResponse(
                x.Id,
                x.WalletId.Value,
                x.Amount.Amount,
                x.BalanceBefore.Amount,
                x.BalanceAfter.Amount,
                x.Type.ToString(),
                x.Status.ToString(),
                x.Reference.Value,
                x.OccurredOnUtc))
            .ToListAsync(cancellationToken);

        return new PagedList<WalletTransactionResponse>(
            items,
            totalCount);
    }

    public async Task<IReadOnlyList<WalletHoldResponse>> GetActiveHoldsAsync(Guid walletId, CancellationToken cancellationToken = default)
    {
        var currentWalletId = WalletId.Create(walletId); 
        var r=  await readDbContext.WalletHolds
            .Where(x =>
                x.WalletId == currentWalletId.Value &&
                x.Status == WalletHoldStatus.Active)
            .OrderByDescending(x => x.PlacedOnUtc)
            .Select(x => new WalletHoldResponse(
                x.Id,
                x.WalletId.Value,
                x.Amount.Amount,
                x.Amount.CurrencyCode.Value,
                x.Status.ToString(),
                x.Reference.Value,
                x.PlacedOnUtc,
                x.ExpiresOnUtc))
            .ToListAsync(cancellationToken);
        return r;
    }
}