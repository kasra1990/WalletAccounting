using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Domain;
using SharedKernel.Domain.ValueObjects.Errors;

namespace SharedKernel.Domain.ValueObjects.Rules;

internal class MoneyRules : IValueObjectRules<decimal>
{
    private MoneyRules()
    {
    }

    public static Result<decimal> Validate(decimal amount)
    {
        return ValidationChain
            .For(amount)
            .Ensure(DecimalRules.IsPositive, MoneyError.AmountNegative);
    }
}