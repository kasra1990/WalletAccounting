using SharedKernel.Domain.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.Errors;

internal static partial class WalletErrors
{
    public static class Id
    {
        public static readonly Error Empty = Error.Validation(
            "Wallet.Id.Empty",
            "Wallet id cannot be empty."
        );
        public static readonly Error NotFound = Error.NotFound(
            "Wallet.Id.NotFound",
            "Wallet id not found."
        );
    }
}