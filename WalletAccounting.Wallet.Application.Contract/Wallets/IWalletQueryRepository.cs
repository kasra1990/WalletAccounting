using SharedKernel.Application.Abstractions.Query;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;

namespace WalletAccounting.Wallet.Application.Contract.Wallets;

public interface IWalletQueryRepository
{
    Task<WalletBalanceResponse?> GetBalanceAsync(
        Guid walletId,
        CancellationToken cancellationToken = default);

    Task<PagedList<WalletTransactionResponse>> GetTransactionsAsync(
        Guid walletId,
        int? pageNumber,
        int? pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WalletHoldResponse>> GetActiveHoldsAsync(
        Guid walletId,
        CancellationToken cancellationToken = default);
}