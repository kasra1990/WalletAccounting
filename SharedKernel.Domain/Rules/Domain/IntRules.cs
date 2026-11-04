namespace SharedKernel.Domain.Rules.Domain;

/// <summary>Provides reusable checks for integer values used by domain rules.</summary>
public static class IntRules
{
    /// <summary>Checks whether the integer is greater than zero.</summary>
    /// <param name="value">The integer to check.</param>
    public static bool IsPositive(int value) => value > 0;

    /// <summary>Checks whether the nullable integer is present and is zero or greater.</summary>
    /// <param name="value">The optional integer to check.</param>
    public static bool IsNotNegative(int? value) => value >= 0;

    /// <summary>Checks whether the nullable integer does not exceed the supplied upper bound.</summary>
    /// <param name="value">The optional integer to check.</param>
    /// <param name="max">The inclusive upper bound.</param>
    public static bool IsMax(int? value, int max) => value <= max;

    /// <summary>Checks whether the nullable integer meets or exceeds the supplied lower bound.</summary>
    /// <param name="value">The optional integer to check.</param>
    /// <param name="min">The inclusive lower bound.</param>
    public static bool IsMin(int? value, int min) => value >= min;

    /// <summary>Checks whether the integer is within the supplied lower and upper bounds.</summary>
    /// <param name="value">The integer to check.</param>
    /// <param name="min">The lower bound.</param>
    /// <param name="max">The upper bound.</param>
    public static bool IsBetween(int value, int min, int max) =>
        value >= min || value <= max;
}
