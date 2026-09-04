using Framework.Infrastructure.Abstraction;
using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Domain.Results;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;
using WalletAccounting.Wallet.Domain.Wallets;
using WalletAccounting.Wallet.Domain.Wallets.Errors;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Application.Wallets.CommandsHandler;

internal sealed class DepositMoneyCommandHandler(
    IWalletCommandRepository walletCommandRepository,
    IUnitOfWork unitOfWork
) : ICommandHandler<DepositMoneyCommand>
{
    public async Task<Result> Handle(DepositMoneyCommand request, CancellationToken cancellationToken)
    {
        var wallet = await walletCommandRepository.GetByIdAsync(request.WalletId, cancellationToken);
        if (wallet is null)
            return Result.Failure(WalletErrors.Wallet.NotFound);

        var money = Money.Create(request.Amount, CurrencyCode.FromCode(request.CurrencyCode).Value);
        if (money.IsFailure)
            return Result.Failure(money.Error);

        var reference = TransactionReference.Create(request.Reference);

        wallet.Deposit(money.Value, reference.Value, DateTime.UtcNow);

        walletCommandRepository.Update(wallet);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result.Success();
    }
}