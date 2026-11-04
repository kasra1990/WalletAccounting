namespace WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;

public sealed record WalletTransactionResponse(
    Guid Id,
    Guid? WalletId,
    decimal Amount,
    decimal BalanceBefore,
    decimal BalanceAfter,
    string Type,
    string Status,
    string Reference,
    DateTime OccurredOnUtc);
