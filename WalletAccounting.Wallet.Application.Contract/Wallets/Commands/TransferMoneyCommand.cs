using ICommand = SharedKernel.Application.Abstractions.Mediator.ICommand;

namespace WalletAccounting.Wallet.Application.Contract.Wallets.Commands;

public record TransferMoneyCommand(
    Guid SourceWalletId,
    Guid DestinationWalletId,
    decimal Amount,
    string CurrencyCode,
    string Reference):ICommand;