using SharedKernel.Domain.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.Errors;

internal static partial class WalletErrors
{
    public static class TransactionReferenceErrors
    {
        public static readonly Error Empty = Error.Validation(
            "Wallet.TransactionReference.Empty",
            "TransactionReference cannot be empty."
        );

        public static Error MaxLength(int maxLength) => Error.Validation(
            "Wallet.TransactionReference.MaxLength",
            $"Transaction reference cannot exceed {maxLength} characters."
        );
    }
}