using Framework.Infrastructure.Abstraction;
using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Domain.Results;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;
using WalletAccounting.Wallet.Domain.Wallets;
using WalletAccounting.Wallet.Domain.Wallets.Errors;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Application.Wallets.CommandsHandler;

internal sealed class TransferMoneyCommandHandler(
    IWalletRepository walletRepository,
    IUnitOfWork unitOfWork
) : ICommandHandler<TransferMoneyCommand>
{
    public async Task<Result> Handle(TransferMoneyCommand request, CancellationToken cancellationToken)
    {
        var sourceWallet = await walletRepository.GetByIdAsync(request.SourceWalletId, cancellationToken);
        if (sourceWallet is null) return Result.Failure(WalletErrors.Wallet.SourceWalletNotFound);

        var destWallet = await walletRepository.GetByIdAsync(request.DestinationWalletId, cancellationToken);
        if (destWallet is null) return Result.Failure(WalletErrors.Wallet.DestinationWalletNotFound);

        var money = Money.Create(request.Amount, CurrencyCode.FromCode(request.CurrencyCode).Value);
        if (money.IsFailure) return Result.Failure(money.Error);

        var reference = TransactionReference.Create(request.Reference);
        if (reference.IsFailure) return Result.Failure(reference.Error);


        var debitForTransfer =
            sourceWallet.DebitForTransfer(money.Value, destWallet.Id, reference.Value, DateTime.UtcNow);
        if (debitForTransfer.IsFailure) return Result.Failure(debitForTransfer.Error);

        var creditForTransfer =
            destWallet.CreditForTransfer(money.Value, sourceWallet.Id, reference.Value, DateTime.UtcNow);
        if (creditForTransfer.IsFailure) return Result.Failure(creditForTransfer.Error);


        walletRepository.Update(sourceWallet);
        walletRepository.Update(destWallet);

        await unitOfWork.CommitAsync(cancellationToken);
        return Result.Success();
    }
}