using System.Text.RegularExpressions;

namespace SharedKernel.Domain.Rules.Domain;

public static class StringRules
{
    public static bool IsNotEmpty(string? value) =>
        !string.IsNullOrEmpty(value);

    public static bool IsLength(string? value, int length) =>
        value is not null && value.Length == length;

    public static bool IsMinLength(string? value, int min) =>
        value is not null && value.Length > min;

    public static bool IsMaxLength(string? value, int max) =>
        value is not null && value.Length <= max;

    public static bool IsPattern(string? value, Regex pattern) =>
        value is not null && pattern.IsMatch(value);
}
