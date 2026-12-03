using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Domain;
using WalletAccounting.Accounting.Domain.JournalEntries.Errors;

namespace WalletAccounting.Accounting.Domain.JournalEntries.ValueObjects;

internal record JournalEntryId : IdBase<Guid>
{
    private JournalEntryId(Guid id) : base(id) { }
    
    public static Result<JournalEntryId> Create(Guid value) =>
        ValidationChain
            .For(value)
            .Ensure(v => GuidRules.IsNotEmpty(v), AccountErrors.EntryId.Empty)
            .Map(v=>new JournalEntryId(v));
}