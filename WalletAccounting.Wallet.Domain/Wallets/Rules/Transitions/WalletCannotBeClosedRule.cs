using SharedKernel.Domain.Errors;
using SharedKernel.Domain.Rules.Domain;
using WalletAccounting.Wallet.Domain.Wallets.Entities;
using WalletAccounting.Wallet.Domain.Wallets.Enums;
using WalletAccounting.Wallet.Domain.Wallets.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.Rules.Transitions;

internal sealed class WalletCannotBeClosedRule:ITransitionRule<WalletAggregate>
{
    public Error Error => WalletErrors.Wallet.IsClosed;

    public bool CanTransition(WalletAggregate entity) => entity.Status != WalletStatus.Closed;


}