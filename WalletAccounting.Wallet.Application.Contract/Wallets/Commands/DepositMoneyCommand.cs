using SharedKernel.Application.Abstractions.Mediator;

namespace WalletAccounting.Wallet.Application.Contract.Wallets.Commands;

public record DepositMoneyCommand(
    Guid WalletId,
    decimal Amount,
    string CurrencyCode,
    string Reference):ICommand;