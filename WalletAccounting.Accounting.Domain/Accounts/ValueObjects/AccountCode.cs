using SharedKernel.Domain.Results;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Accounting.Domain.Accounts.Rules.Validations;

namespace WalletAccounting.Accounting.Domain.Accounts.ValueObjects;

internal sealed record AccountCode
{
    public string Value { get;}

    private AccountCode(string value) => Value = value;

    
    public static Result<AccountCode> Create(string value) =>
        ValueObjectFactory.Create(value, AccountCodeRules.Validate,p=> new AccountCode(value));
}