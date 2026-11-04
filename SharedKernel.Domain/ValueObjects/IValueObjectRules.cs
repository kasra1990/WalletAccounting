using SharedKernel.Domain.Results;

namespace SharedKernel.Domain.ValueObjects;

/// <summary>Defines validation that must pass before a raw value can become a value object.</summary>
/// <typeparam name="T">The raw value type accepted by the value object.</typeparam>
public interface IValueObjectRules<T>
{
    /// <summary>Validates a raw value and returns either the accepted value or a domain error.</summary>
    /// <param name="value">The untrusted or unnormalized value to check.</param>
    /// <returns>A successful result containing the accepted value, or a failure describing why it was rejected.</returns>
    static abstract Result<T> Validate(T value);
}
