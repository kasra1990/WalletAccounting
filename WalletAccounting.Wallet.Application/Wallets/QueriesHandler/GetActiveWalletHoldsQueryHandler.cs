using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Domain.Results;
using WalletAccounting.Wallet.Application.Contract.Wallets;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;
using WalletAccounting.Wallet.Application.Contract.Wallets.Queries;

namespace WalletAccounting.Wallet.Application.Wallets.QueriesHandler;

public class GetActiveWalletHoldsQueryHandler(
    IWalletQueryRepository repository
) : IQueryHandler<GetActiveWalletHoldsQuery, IReadOnlyList<WalletHoldResponse>>
{
    public async Task<Result<IReadOnlyList<WalletHoldResponse>>> Handle(GetActiveWalletHoldsQuery request,
        CancellationToken cancellationToken)
    {
        var result = await repository.GetActiveHoldsAsync(request.WalletId, cancellationToken);
        return Result<IReadOnlyList<WalletHoldResponse>>.Success(result);
    }
}