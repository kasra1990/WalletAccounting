using SharedKernel.Domain.Errors;
using SharedKernel.Domain.Rules.Invariant;
using WalletAccounting.Accounting.Domain.Accounts.Entities;
using WalletAccounting.Accounting.Domain.Accounts.Errors;

namespace WalletAccounting.Accounting.Domain.Accounts.Rules.Business;

internal sealed class CanInActiveAccountRule() : ICheckRule<AccountAggregate>
{
    public Error Error => AccountErrors.Account.AlreadyInactive;

    public bool IsBroken(AccountAggregate entity) => !entity.IsActive;
}