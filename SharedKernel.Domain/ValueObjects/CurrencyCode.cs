using SharedKernel.Domain.Results;
using SharedKernel.Domain.ValueObjects.Rules;

namespace SharedKernel.Domain.ValueObjects;

public sealed record CurrencyCode
{
    public string Value { get; }

    private CurrencyCode(string value) => Value = value;

    public static Result<CurrencyCode> FromCode(string code) =>
        ValueObjectFactory.Create(code, CurrencyCodeRules.Validate, p => new CurrencyCode(p));

    public static CurrencyCode IRR => new("IRR");
    public static CurrencyCode USD => new("USD");
    public static CurrencyCode EUR => new("EUR");

    public override string ToString() => Value;
}