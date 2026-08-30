using SharedKernel.Application.Abstractions.Mediator;

namespace WalletAccounting.Wallet.Application.Contract.Wallets.Commands;

public record PlaceHoldCommandCommand(
    Guid WalletId,
    decimal Amount,
    string CurrencyCode,
    string Reference,
    DateTime? ExpiresOnUtc
    ):ICommand;