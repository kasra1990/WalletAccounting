using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules.Domain;
using SharedKernel.Domain.ValueObjects.Errors;

namespace SharedKernel.Domain.ValueObjects.Rules;

internal class CurrencyCodeRules : IValueObjectRules<string>
{
    private CurrencyCodeRules()
    {
    }

    private const int CurrencyLength = 3;


    public static Result<string> Validate(string value) =>
        ValidationChain
            .For(value)
            .Ensure(StringRules.IsNotEmpty, CurrencyCodeError.Empty)
            .Ensure(v => StringRules.IsLength(v, CurrencyLength), CurrencyCodeError.Length(CurrencyLength));
}