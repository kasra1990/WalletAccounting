using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules;
using SharedKernel.Domain.Rules.Domain;
using SharedKernel.Domain.ValueObjects;
using WalletAccounting.Wallet.Domain.Wallets.Errors;

namespace WalletAccounting.Wallet.Domain.Wallets.Rules.Validations;

internal class MoneyRules : IValueObjectRules<decimal>
{
    private MoneyRules()
    {
    }

    public static Result<decimal> Validate(decimal amount)
    {
        return ValidationChain
            .For(amount)
            .Ensure(DecimalRules.IsPositive, WalletErrors.MoneyError.AmountNegative);
    }
}