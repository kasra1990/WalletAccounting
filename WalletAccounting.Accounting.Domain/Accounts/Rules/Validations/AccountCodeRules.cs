using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Domain;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Accounting.Domain.Accounts.Errors;

namespace WalletAccounting.Accounting.Domain.Accounts.Rules.Validations;

internal class AccountCodeRules : IValueObjectRules<string>
{
    private AccountCodeRules()
    {
    }

    public static Result<string> Validate(string value) =>
        ValidationChain
            .For(value)
            .Ensure(StringRules.IsNotEmpty, AccountErrors.Account.CodeRequired)
            .Ensure(p => StringRules.IsMaxLength(p, 30) && StringRules.IsMinLength(p, 3),
                AccountErrors.Account.InvalidCodeLength);
}