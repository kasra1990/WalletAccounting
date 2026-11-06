using Framework.Infrastructure.Abstraction;
using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;
using WalletAccounting.Wallet.Domain.Wallets;
using WalletAccounting.Wallet.Domain.Wallets.Errors;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Application.Wallets.CommandsHandler;

internal sealed class PlaceHoldCommandHandler(
    IWalletCommandRepository walletCommandRepository,
    IUnitOfWork unitOfWork
) : ICommandHandler<PlaceHoldCommand>
{
    public async Task<Result> Handle(PlaceHoldCommand request, CancellationToken cancellationToken)
    {
        var wallet = await walletCommandRepository.GetByIdAsync(request.WalletId, cancellationToken);
        if (wallet is null) return Result.Failure(WalletErrors.Wallet.NotFound);

        var money = Money.Create(request.Amount, CurrencyCode.FromCode(request.CurrencyCode).Value);
        if (money.IsFailure) return Result.Failure(money.Error);

        var reference = TransactionReference.Create(request.Reference);
        if (reference.IsFailure) return Result.Failure(reference.Error);

        var holdId = wallet.PlaceHold(money.Value, reference.Value, DateTime.UtcNow, request.ExpiresOnUtc);
        if (holdId.IsFailure) return Result.Failure(holdId.Error);

        walletCommandRepository.Update(wallet);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}