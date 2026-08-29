using SharedKernel.Domain.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.Errors;

internal static partial class WalletErrors
{
    public static class MoneyError
    {
        public static readonly Error AmountNegative = Error.Validation(
            "Wallet.Money.AmountNegative",
            "Money amount cannot be negative."
        );

        public static readonly Error CurrencyNotFound = Error.Validation(
            "Wallet.Money.CurrencyNotFound",
            "Money currency not found."
        );
        public static readonly Error CurrencyEmpty = Error.Validation(
            "Wallet.Money.CurrencyEmpty",
            "Money currency cannot be empty."
        );
        public static readonly Error CurrencyMismatch = Error.Validation(
            "Wallet.Money.CurrencyMismatch",
            "Money currency mismatch."
        );
        public static readonly Error InsufficientBalance = Error.Validation(
            "Wallet.Money.InsufficientBalance",
            "Insufficient Balance."
        );
        
        public static readonly Error BalanceIsNotZero = Error.Validation(
            "Wallet.Money.BalanceIsNotZero",
            "Wallet balance is not zero."
        );
    }
}
