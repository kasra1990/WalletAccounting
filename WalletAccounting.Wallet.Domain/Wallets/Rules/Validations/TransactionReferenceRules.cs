using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules;
using SharedKernel.Domain.Rules.Domain;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.Rules.Validations;

internal class TransactionReferenceRules : IValueObjectRules<string>
{
    private TransactionReferenceRules()
    {
    }

    private const int MaxLength = 100;

    public static Result<string> Validate(string value) =>
        ValidationChain
            .For(value)
            .Ensure(StringRules.IsNotEmpty, WalletErrors.TransactionReferenceErrors.Empty)
            .Ensure(p => StringRules.IsMaxLength(p, MaxLength),
                WalletErrors.TransactionReferenceErrors.MaxLength(MaxLength));
}