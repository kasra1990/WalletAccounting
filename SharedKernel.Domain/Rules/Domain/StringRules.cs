using System.Text.RegularExpressions;

namespace SharedKernel.Domain.Rules.Domain;

/// <summary>Provides reusable string checks for domain validation rules.</summary>
public static class StringRules
{
    /// <summary>Checks that the string is neither null nor empty.</summary>
    /// <param name="value">The optional text to check.</param>
    public static bool IsNotEmpty(string? value) =>
        !string.IsNullOrEmpty(value);

    /// <summary>Checks that the string has exactly the requested number of characters.</summary>
    /// <param name="value">The optional text to check.</param>
    /// <param name="length">The exact required character count.</param>
    public static bool IsLength(string? value, int length) =>
        value is not null && value.Length == length;

    /// <summary>Checks that the string length is greater than the supplied minimum.</summary>
    /// <param name="value">The optional text to check.</param>
    /// <param name="min">The minimum threshold used by the current implementation.</param>
    public static bool IsMinLength(string? value, int min) =>
        value is not null && value.Length > min;

    /// <summary>Checks that the string length is no greater than the supplied maximum.</summary>
    /// <param name="value">The optional text to check.</param>
    /// <param name="max">The inclusive maximum character count.</param>
    public static bool IsMaxLength(string? value, int max) =>
        value is not null && value.Length <= max;

    /// <summary>Checks that the string matches the supplied regular expression.</summary>
    /// <param name="value">The optional text to check.</param>
    /// <param name="pattern">The regular expression that defines accepted text.</param>
    public static bool IsPattern(string? value, Regex pattern) =>
        value is not null && pattern.IsMatch(value);
}
