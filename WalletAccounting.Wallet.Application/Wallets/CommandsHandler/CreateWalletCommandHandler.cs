using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Domain.Results;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;
using WalletAccounting.Wallet.Domain.Wallets;

namespace WalletAccounting.Wallet.Application.Wallets.CommandsHandler;

internal sealed class CreateWalletCommandHandler(IWalletRepository repository)
    : ICommandHandler<CreateWalletCommand, CreateWalletResponse>
{
    public Task<Result<CreateWalletResponse>> Handle(CreateWalletCommand request, CancellationToken cancellationToken)
    {
        //
    }
}