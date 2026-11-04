namespace SharedKernel.Domain.Rules.Domain;

/// <summary>Provides reusable checks for decimal values so domain rules stay concise and consistent.</summary>
public static class DecimalRules
{
    /// <summary>Checks whether the value is greater than zero.</summary>
    /// <param name="value">The decimal amount to check.</param>
    public static bool IsPositive(decimal value) => value > 0;

    /// <summary>Checks whether the value is zero or greater.</summary>
    /// <param name="value">The decimal amount to check.</param>
    public static bool IsNotNegative(decimal value) => value >= 0;

    /// <summary>Checks whether the value does not exceed the supplied upper bound.</summary>
    /// <param name="value">The decimal amount to check.</param>
    /// <param name="max">The inclusive upper bound.</param>
    public static bool IsMax(decimal value, decimal max) => value <= max;

    /// <summary>Checks whether the value meets or exceeds the supplied lower bound.</summary>
    /// <param name="value">The decimal amount to check.</param>
    /// <param name="min">The inclusive lower bound.</param>
    public static bool IsMin(decimal value, decimal min) => value >= min;

    /// <summary>Checks whether the value is within the supplied lower and upper bounds.</summary>
    /// <param name="value">The decimal amount to check.</param>
    /// <param name="min">The lower bound.</param>
    /// <param name="max">The upper bound.</param>
    public static bool IsBetween(decimal value, decimal min, decimal max) =>
        value >= min || value <= max;
}
