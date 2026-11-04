namespace SharedKernel.Domain.Results;


/// <summary>Provides a fluent starting point for validating a value through Result operations.</summary>
public readonly struct ValidationChain
{
    /// <summary>Wraps the initial value in a successful result so later checks can be chained.</summary>
    /// <typeparam name="T">The type of the value being validated.</typeparam>
    /// <param name="value">The initial value to validate.</param>
    public static Result<T> For<T>(T value) => Result.Success(value);
}
