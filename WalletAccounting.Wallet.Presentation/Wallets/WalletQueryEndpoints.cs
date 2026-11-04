using Framework.Presentation;
using Framework.Presentation.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Application.Abstractions.Query;
using SharedKernel.Domain.Results;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;
using WalletAccounting.Wallet.Application.Contract.Wallets.Queries;

namespace WalletAccounting.Wallet.Presentation.Wallets;

public sealed class WalletQueryEndpoints:IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("api/v1/wallets").WithTags("Wallet Queries");
        
        group.MapGet(
            "/{walletId:guid}/balance",
            async (
                Guid walletId,
                IDispatcher dispatcher,
                CancellationToken cancellationToken) =>
            {
                
                var result = await dispatcher.Send(new GetWalletBalanceQuery(walletId), cancellationToken);
                return result.ToHttpResult();
            }).Produces<Result<WalletBalanceResponse>>();

        group.MapGet(
            "/{walletId:guid}/transactions",
            async (
                Guid walletId,
                int? pageNumber,
                int? pageSize,
                IDispatcher dispatcher,
                CancellationToken cancellationToken) =>
            {
                var query = new GetWalletTransactionsQuery(walletId)
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                };
                var result = await dispatcher.Send(query, cancellationToken);
                return result.ToHttpResult();
            }).Produces<Result<PagedList<WalletTransactionResponse>>>();

        group.MapGet(
            "/{walletId:guid}/holds",
            async (
                Guid walletId,
                IDispatcher dispatcher,
                CancellationToken cancellationToken) =>
            {
                var result = await dispatcher.Send(new GetActiveWalletHoldsQuery(walletId), cancellationToken);
                return result.ToHttpResult();
            }).Produces<Result<IReadOnlyList<WalletHoldResponse>>>();

    }
}