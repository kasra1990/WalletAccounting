namespace WalletAccounting.Wallet.Presentation.Requests;

public record PlaceHoldRequest(decimal Amount, string CurrencyCode, string Reference, DateTime? ExpiresOnUtc);
