using SharedKernel.Domain.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.Errors;

internal static partial class WalletErrors
{
    public static class CurrencyCode
    {
        public static readonly Error Empty = Error.Validation(
            "Wallet.Currency.Empty",
            "Currency code is required"
        );

        public static Error Length(int exactLength) => Error.Validation(
            "Wallet.Currency.ExactLength",
            $"Currency code must have {exactLength} characters"
        );
        
        public static Error CurrencyIsNotMach= Error.Validation(
            "Wallet.Currency.IsNotMatch",
            "Currency is not match"
        );
    }
}