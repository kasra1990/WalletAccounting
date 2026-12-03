using SharedKernel.Domain.Errors;
using SharedKernel.Domain.Rules.Invariant;
using SharedKernel.Domain.ValueObjects.Errors;
using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Domain.Wallets.Rules.Business;

internal sealed class WalletBalanceMustBeZeroToCloseRule:ICheckRule<WalletAggregate>
{

    public Error Error => MoneyError.BalanceIsNotZero;

    public bool IsBroken(WalletAggregate entity) => entity.TotalBalance.IsZero;


}