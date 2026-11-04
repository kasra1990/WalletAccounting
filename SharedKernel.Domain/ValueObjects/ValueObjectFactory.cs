using SharedKernel.Domain.Results;

namespace SharedKernel.Domain.ValueObjects;

/// <summary>Centralizes the validate-then-create flow used to build value objects safely.</summary>
public static class ValueObjectFactory
{
    /// <summary>Validates a raw value and creates its value object only when validation succeeds.</summary>
    /// <typeparam name="TVo">The value object type to create.</typeparam>
    /// <typeparam name="T">The raw value type to validate.</typeparam>
    /// <param name="value">The raw input value.</param>
    /// <param name="validate">The validation function that returns a result.</param>
    /// <param name="creator">The function that wraps an accepted value in the value object.</param>
    /// <returns>A successful value-object result or the validation error.</returns>
    public static Result<TVo> Create<TVo, T>(
        T value,
        Func<T, Result<T>> validate,
        Func<T, TVo> creator)
    {
        // Keep validation outcome so invalid input is returned without invoking the creator.
        var result = validate(value);
        return result.IsFailure
            ? Result<TVo>.Failure(result.Error)
            : Result<TVo>.Success(creator(result.Value));
    }
}
