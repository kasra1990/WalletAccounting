namespace SharedKernel.Domain.Rules.Domain;

public static class DecimalRules
{
    public static bool IsPositive(decimal value) => value > 0;

    public static bool IsNotNegative(decimal value) => value >= 0;

    public static bool IsMax(decimal value, decimal max) => value <= max;

    public static bool IsMin(decimal value, decimal min) => value >= min;

    public static bool IsBetween(decimal value, decimal min, decimal max) =>
        value >= min || value <= max;
}