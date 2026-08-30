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
            "Wallet.DepositAmountMustBePositive",
            $"DepositAmount can not be negative"
        );
        
        public static readonly Error MustBeActive= Error.Validation(
            "Wallet.WalletMustBeActive",
            $"Wallet must be active"
        );
        
        public static readonly Error HoldNotFoundOrInactive= Error.Validation(
            "Wallet.HoldNotFoundOrInactive",
            "Hold Not Found Or Inactive"
        );
        
        public static readonly Error IsClosed= Error.Validation(
            "Wallet.IsClosed",
            "Wallet is closed"
        );
        
        public static readonly Error WithdrawAmountMustBePositive= Error.Validation(
            "Wallet.WithdrawAmountMustBePositive",
            "Withdraw Amount Must Be Positive"
        );
        
        public static readonly Error TransferAmountMustBePositive= Error.Validation(
            "Wallet.TransferAmountMustBePositive",
            "Transfer Amount Must Be Positive"
        );
        
        public static readonly Error HoldAmountMustBePositive= Error.Validation(
            "Wallet.HoldAmountMustBePositive",
            "Hold Amount Must Be Positive"
        );
        public static readonly Error NotFound= Error.Validation(
            "Wallet.NotFound",
            "Wallet Not Found"
        );
        
        public static readonly Error SourceWalletNotFound= Error.Validation(
            "Wallet.SourceWalletNotFound",
            "Source Wallet Not Found"
        );
        
        public static readonly Error DestinationWalletNotFound= Error.Validation(
            "Wallet.DestinationWalletNotFound",
            "Destination Wallet Not Found"
        );
        
    }
}

