using SharedKernel.Domain.Errors;
using SharedKernel.Domain.Rules.Invariant;
using WalletAccounting.Accounting.Domain.Entities;
using WalletAccounting.Accounting.Domain.Enums;
using WalletAccounting.Accounting.Domain.Errors;

namespace WalletAccounting.Accounting.Domain.Rules.Business;

internal sealed class JournalEntryMustBeBalancedRule() : ICheckRule<JournalEntryAggregate>
{
    public Error Error => AccountErrors.JournalEntry.NoBalanced;

    public bool IsBroken(JournalEntryAggregate entity)
    {
        var totalDebits = entity.Lines
            .Where(l => l.Direction == EntryDirection.Debit)
            .Sum(l => l.Amount.Amount);

        var totalCredits = entity.Lines
            .Where(l => l.Direction == EntryDirection.Credit)
            .Sum(l => l.Amount.Amount);

        return totalDebits != totalCredits;
    }
}