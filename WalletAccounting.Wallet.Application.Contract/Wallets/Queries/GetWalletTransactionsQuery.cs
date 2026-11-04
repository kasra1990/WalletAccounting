using SharedKernel.Application.Abstractions.Mediator;
using SharedKernel.Application.Abstractions.Query;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;

namespace WalletAccounting.Wallet.Application.Contract.Wallets.Queries;

public record GetWalletTransactionsQuery(Guid WalletId) : PagedParam, IQuery<PagedList<WalletTransactionResponse>>;