using SharedKernel.Application.Abstractions.Mediator;

namespace WalletAccounting.Wallet.Application.Contract.Wallets.Commands;

public record WithdrawMoneyCommand(
    Guid WalletId,
    decimal Amount,
    string CurrencyCode,
    string Reference):ICommand;