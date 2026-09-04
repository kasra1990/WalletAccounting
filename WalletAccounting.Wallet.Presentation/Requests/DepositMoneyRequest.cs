namespace WalletAccounting.Wallet.Presentation.Requests;

public record DepositMoneyRequest(decimal Amount, string CurrencyCode, string Reference);
