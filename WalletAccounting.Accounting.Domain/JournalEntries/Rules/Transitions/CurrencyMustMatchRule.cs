using SharedKernel.Domain.Errors;
using SharedKernel.Domain.Rules.Domain;
using SharedKernel.Domain.ValueObjects;
using SharedKernel.Domain.ValueObjects.Errors;
using WalletAccounting.Accounting.Domain.Entities;
using WalletAccounting.Accounting.Domain.JournalEntries.Entities;

namespace WalletAccounting.Accounting.Domain.Rules.Transitions;

internal class CurrencyMustMatchRule(CurrencyCode currencyCode) : ITransitionRule<JournalEntryAggregate>
{
    
    public Error Error => CurrencyCodeError.CurrencyIsNotMach;
    public bool CanTransition(JournalEntryAggregate entity)=> entity.Currency.Value ==  currencyCode.Value;


}