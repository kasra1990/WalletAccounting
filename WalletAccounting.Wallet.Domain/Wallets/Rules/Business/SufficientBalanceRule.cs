using SharedKernel.Domain.Errors;
using SharedKernel.Domain.Rules.Invariant;
using SharedKernel.Domain.ValueObjects;
using SharedKernel.Domain.ValueObjects.Errors;
using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Domain.Wallets.Rules.Business;

internal sealed class SufficientBalanceRule(Money amount) : ICheckRule<WalletAggregate>
{
    public Error Error =>MoneyError.InsufficientBalance;

    public bool IsBroken(WalletAggregate entity) => entity.AvailableBalance.Amount < amount.Amount;
}