using SharedKernel.Domain.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.Errors;

internal static partial class WalletErrors
{
    public static class Wallet
    {
        public static readonly Error Exist = Error.Validation(
            "Wallet.Wallet.Exist",
            "Wallet already exists for this user and currency"
        );

        public static readonly Error BalanceConNotNegative= Error.Validation(
            "Wallet.AvailableBalance.BalanceConNotNegative",
            $"AvailableBalance can not be negative"
        );
        
        public static readonly Error DepositAmountMustBePositive= Error.Validation(
            "Wallet.Deposit.DepositAmountMustBePositive",
            $"DepositAmount can not be negative"
        );
    }
}

