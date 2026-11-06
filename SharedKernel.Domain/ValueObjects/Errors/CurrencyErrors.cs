using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.ValueObjects.Errors;

public static class CurrencyCodeError
{
    public static readonly Error Empty = Error.Validation(
        "Currency.Empty",
        "Currency code is required"
    );

    public static Error Length(int exactLength) => Error.Validation(
        "Currency.ExactLength",
        $"Currency code must have {exactLength} characters"
    );

    public static Error CurrencyIsNotMach = Error.Validation(
        "Currency.IsNotMatch",
        "Currency is not match"
    );
}