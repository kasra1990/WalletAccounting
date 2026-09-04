namespace WalletAccounting.Wallet.Presentation.Requests;

public record WithdrawMoneyRequest(decimal Amount, string CurrencyCode, string Reference);