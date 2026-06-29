namespace WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;

public record CreateWalletResponse(Guid WalletId, Guid UserId, string CurrencyCode);