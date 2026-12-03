using System;
using System.Collections.Generic;
using System.Text;
using SharedKernel.Domain.Primitives;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Domain;
using AccountErrors = WalletAccounting.Accounting.Domain.JournalEntries.Errors.AccountErrors;

namespace WalletAccounting.Accounting.Domain.ValueObjects;


internal record AccountId : IdBase<Guid>
{
    private AccountId(Guid id) : base(id) { }
    
    public static Result<AccountId> Create(Guid value) =>
        ValidationChain
            .For(value)
            .Ensure(v => GuidRules.IsNotEmpty(v), AccountErrors.Id.Empty)
            .Map(v=>new AccountId(v));
}