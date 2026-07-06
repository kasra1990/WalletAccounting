using SharedKernel.Domain.Errors;
using SharedKernel.Domain.Rules.Invariant;
using WalletAccounting.Wallet.Domain.Wallets.Entities;
using WalletAccounting.Wallet.Domain.Wallets.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.Rules.Invariants;

internal sealed class BalanceCanNotNegativeRule : ICheckRule<WalletAggregate>
{
    public Error Error => WalletErrors.Wallet.BalanceConNotNegative;

    public bool IsBroken(WalletAggregate entity) =>
        entity.AvailableBalance.IsPositive;
}