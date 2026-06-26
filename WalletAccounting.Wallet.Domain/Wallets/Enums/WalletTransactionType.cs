namespace WalletAccounting.Wallet.Domain.Wallets.Enums;

internal enum WalletTransactionType
{
    Deposit = 1,
    Withdrawal = 2,
    TransferOut = 3,
    TransferIn = 4,
    Hold = 5,
    HoldRelease = 6,
    Refund = 7
}