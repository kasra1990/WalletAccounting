using SharedKernel.Application.Abstractions.Mediator;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;

namespace WalletAccounting.Wallet.Application.Contract.Wallets.Queries;

public record GetActiveWalletHoldsQuery(Guid WalletId):IQuery<IReadOnlyList<WalletHoldResponse>>;