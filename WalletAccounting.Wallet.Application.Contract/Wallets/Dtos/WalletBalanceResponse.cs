namespace WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;

public sealed record WalletBalanceResponse(
    Guid WalletId,
    Guid UserId,
    decimal AvailableBalance,
    decimal HeldBalance,
    decimal TotalBalance,
    string CurrencyCode,
    string Status);
