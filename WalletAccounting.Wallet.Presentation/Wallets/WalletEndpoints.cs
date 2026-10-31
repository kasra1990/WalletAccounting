using Framework.Presentation;
using Framework.Presentation.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Domain.Results;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;
using WalletAccounting.Wallet.Presentation.Requests;

namespace WalletAccounting.Wallet.Presentation.Wallets;

public sealed class WalletEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("api/v1/wallets").WithTags("Wallets");

        // 1. Create Wallet
        group.MapPost("/", async (
            CreateWalletCommand command,
            IDispatcher dispatcher,
            CancellationToken ct) =>
        {
            var result = await dispatcher.Send(command,ct);
            return result.ToHttpResult();
        }).Produces<Result<CreateWalletResult>>();

        // 2. Deposit
        group.MapPost("/{id:guid}/deposit", async (
            Guid id,
            DepositMoneyRequest request,
            IDispatcher dispatcher,
            CancellationToken ct) =>
        {
            var command = new DepositMoneyCommand(id, request.Amount, request.CurrencyCode, request.Reference);
            var result = await dispatcher.Send(command,ct);
            return result.ToHttpResult();
        }).Produces<Result>();

        // 3. Withdraw
        group.MapPost("/{id:guid}/withdraw", async (
            Guid id,
            WithdrawMoneyRequest request,
            IDispatcher dispatcher,
            CancellationToken ct) =>
        {
            var command = new WithdrawMoneyCommand(id, request.Amount, request.CurrencyCode, request.Reference);
            var result = await dispatcher.Send(command,ct);
            return result.ToHttpResult();
        }).Produces<Result>();

        // 4. Transfer
        group.MapPost("/transfers", async (
            TransferMoneyCommand command,
            IDispatcher dispatcher,
            CancellationToken ct) =>
        {
            var result = await dispatcher.Send(command,ct);
            return result.ToHttpResult();
        }).Produces<Result>();

        // 5. Place Hold
        group.MapPost("/{id:guid}/holds", async (
            Guid id, 
            PlaceHoldRequest request,
            IDispatcher dispatcher,
            CancellationToken ct) =>
        {
            var command = new PlaceHoldCommand(id, request.Amount, request.CurrencyCode, request.Reference, request.ExpiresOnUtc);
            var result = await dispatcher.Send(command,ct);
            return result.ToHttpResult();
        }).Produces<Result>();

        // 6. Release Hold
        group.MapPost("/{id:guid}/holds/{holdId:guid}/release", async (
            Guid id,
            Guid holdId,
            IDispatcher dispatcher,
            CancellationToken ct) =>
        {
            var command = new ReleaseHoldCommand(id, holdId);
            var result = await dispatcher.Send(command,ct);
            return result.ToHttpResult();
        }).Produces<Result>();
    }
}