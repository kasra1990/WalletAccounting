using SharedKernel.Application.Abstractions.Query;

namespace WalletAccounting.Wallet.Application.Wallets.QueriesHandler;

public interface IWalletQueryService:IQueryService<WalletReadModel>
{
    
}