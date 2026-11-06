using Framework.Infrastructure.Abstraction;
using SharedKernel.Application.Abstractions.Identity;
using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Application.Contract.Wallets.Commands;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;
using WalletAccounting.Wallet.Domain.Wallets;
using WalletAccounting.Wallet.Domain.Wallets.Entities;
using WalletAccounting.Wallet.Domain.Wallets.Errors;
using WalletAccounting.Wallet.Domain.Wallets.ValueObjects;

namespace WalletAccounting.Wallet.Application.Wallets.CommandsHandler;

internal sealed class CreateWalletCommandHandler(
    IWalletCommandRepository commandRepository,
    IUnitOfWork unitOfWork,
    IIdGenerator<Guid> idGenerator)
    : ICommandHandler<CreateWalletCommand, CreateWalletResult>
{
    public async Task<Result<CreateWalletResult>> Handle(CreateWalletCommand request,
        CancellationToken cancellationToken)
    {
        var walletId = WalletId.Create(idGenerator.NewId());
        if (walletId.IsFailure) return Result<CreateWalletResult>.Failure(walletId.Error);

        var currency = CurrencyCode.FromCode(request.CurrencyCode);
        if (currency.IsFailure) return Result<CreateWalletResult>.Failure(currency.Error);

        var alreadyExist = await commandRepository.ExistsAsync(
            request.UserId,
            currency.Value.Value,
            cancellationToken
        );

        if (alreadyExist) return Result<CreateWalletResult>.Failure(WalletErrors.Wallet.Exist);

        var wallet = WalletAggregate.Create(
            walletId.Value,
            request.UserId,
            currency.Value.Value,
            DateTime.UtcNow);

        await commandRepository.AddAsync(wallet, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
        return Result<CreateWalletResult>.Success(new CreateWalletResult(walletId.Value.Value));
    }
}