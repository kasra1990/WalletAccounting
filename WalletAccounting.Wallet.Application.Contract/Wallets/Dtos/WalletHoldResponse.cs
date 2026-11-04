namespace WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;

public sealed record WalletHoldResponse(
    Guid Id,
    Guid? WalletId,
    decimal? Amount,
    string? CurrencyCode,
    string? Status,
    string? Reference,
    DateTime? PlacedOnUtc,
    DateTime? ExpiresOnUtc);