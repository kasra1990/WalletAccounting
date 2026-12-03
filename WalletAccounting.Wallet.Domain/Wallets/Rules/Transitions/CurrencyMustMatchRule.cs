using SharedKernel.Domain.Errors;
using SharedKernel.Domain.Rules.Domain;
using SharedKernel.Domain.ValueObjects;
using SharedKernel.Domain.ValueObjects.Errors;
using WalletAccounting.Wallet.Domain.Wallets.Entities;

namespace WalletAccounting.Wallet.Domain.Wallets.Rules.Transitions;

internal class CurrencyMustMatchRule(CurrencyCode currencyCode) : ITransitionRule<WalletAggregate>
{

    public Error Error => CurrencyCodeError.CurrencyIsNotMach;
    public bool CanTransition(WalletAggregate entity)=> entity.Currency.Value ==  currencyCode.Value;


}