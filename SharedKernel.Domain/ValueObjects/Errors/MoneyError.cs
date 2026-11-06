using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.ValueObjects.Errors;

public static class MoneyError
{
    public static readonly Error AmountNegative = Error.Validation(
        "Money.AmountNegative",
        "Money amount cannot be negative."
    );

    public static readonly Error CurrencyNotFound = Error.Validation(
        "Money.CurrencyNotFound",
        "Money currency not found."
    );

    public static readonly Error CurrencyEmpty = Error.Validation(
        "Money.CurrencyEmpty",
        "Money currency cannot be empty."
    );

    public static readonly Error CurrencyMismatch = Error.Validation(
        "Money.CurrencyMismatch",
        "Money currency mismatch."
    );

    public static readonly Error InsufficientBalance = Error.Validation(
        "Money.InsufficientBalance",
        "Insufficient Balance."
    );

    public static readonly Error BalanceIsNotZero = Error.Validation(
        "Money.BalanceIsNotZero",
        "Wallet balance is not zero."
    );
}