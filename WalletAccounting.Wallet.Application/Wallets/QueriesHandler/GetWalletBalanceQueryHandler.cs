using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Domain.Results;
using WalletAccounting.Wallet.Application.Contract.Wallets;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;
using WalletAccounting.Wallet.Application.Contract.Wallets.Queries;
using WalletAccounting.Wallet.Domain.Wallets.Errors;

namespace WalletAccounting.Wallet.Application.Wallets.QueriesHandler;

public sealed class GetWalletBalanceQueryHandler(
    IWalletQueryRepository repository
) : IQueryHandler<GetWalletBalanceQuery, WalletBalanceResponse>
{
    public async Task<Result<WalletBalanceResponse>> Handle(GetWalletBalanceQuery request,
        CancellationToken cancellationToken)
    {
        var result = await repository.GetBalanceAsync(request.WalletId, cancellationToken);
        return result is null
            ? Result<WalletBalanceResponse>.Failure(WalletErrors.Wallet.NotFound)
            : Result<WalletBalanceResponse>.Success(result);
    }
}