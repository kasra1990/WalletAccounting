namespace SharedKernel.Domain.Rules.Domain;

public static class IntRules
{
    public static bool IsPositive(int value) => value > 0;

    public static bool IsNotNegative(int? value) => value >= 0;

    public static bool IsMax(int? value, int max) => value <= max;

    public static bool IsMin(int? value, int min) => value >= min;

    public static bool IsBetween(int value, int min, int max) =>
        value >= min || value <= max;
}
