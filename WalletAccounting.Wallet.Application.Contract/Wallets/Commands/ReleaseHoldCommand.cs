using SharedKernel.Application.Abstractions.Mediator;

namespace WalletAccounting.Wallet.Application.Contract.Wallets.Commands;

public record ReleaseHoldCommand(Guid WalletId, Guid HoldId):ICommand;