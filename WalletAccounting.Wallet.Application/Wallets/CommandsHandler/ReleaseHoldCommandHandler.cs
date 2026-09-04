using Framework.Infrastructure.Abstraction;
using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Domain.Results;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;
using WalletAccounting.Wallet.Domain.Wallets;
using WalletAccounting.Wallet.Domain.Wallets.Errors;

namespace WalletAccounting.Wallet.Application.Wallets.CommandsHandler;

internal sealed class ReleaseHoldCommandHandler(
    IWalletCommandRepository walletCommandRepository,
    IUnitOfWork unitOfWork
) : ICommandHandler<ReleaseHoldCommand>
{
    public async Task<Result> Handle(ReleaseHoldCommand request, CancellationToken cancellationToken)
    {
        var wallet = await walletCommandRepository.GetByIdAsync(request.WalletId, cancellationToken);
        if (wallet is null) return Result.Failure(WalletErrors.Wallet.NotFound);
        
        var releaseHold = wallet.ReleaseHold(request.HoldId,DateTime.UtcNow);
        if(releaseHold.IsFailure) return  Result.Failure(releaseHold.Error);
        
        walletCommandRepository.Update(wallet);
        await unitOfWork.CommitAsync(cancellationToken);
        return Result.Success();
    }
}