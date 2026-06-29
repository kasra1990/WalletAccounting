using SharedKernel.Application.Abstractions.Mediator;
using WalletAccounting.Wallet.Application.Contract.Wallets.Dtos;

namespace WalletAccounting.Wallet.Application.Contract.Wallets.Commands;

public sealed record CreateWalletCommand(Guid UserId, string CurrencyCode) : ICommand<CreateWalletResponse>;