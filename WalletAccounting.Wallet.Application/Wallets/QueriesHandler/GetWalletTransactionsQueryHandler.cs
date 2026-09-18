using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Application.Abstractions.Query;
using SharedKernel.Domain.Results;
using WalletAccounting.Wallet.Application.Contract.Wallets;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;
using WalletAccounting.Wallet.Application.Contract.Wallets.Queries;

namespace WalletAccounting.Wallet.Application.Wallets.QueriesHandler;

public sealed class GetWalletTransactionsQueryHandler(
    IWalletQueryRepository repository
) : IQueryHandler<GetWalletTransactionsQuery, PagedList<WalletTransactionResponse>>
{
    public async Task<Result<PagedList<WalletTransactionResponse>>> Handle(
        GetWalletTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        var result = await repository.GetTransactionsAsync(
            request.WalletId, request.PageNumber!.Value, request.PageSize!.Value, cancellationToken);
        return Result<PagedList<WalletTransactionResponse>>.Success(result);
    }
}