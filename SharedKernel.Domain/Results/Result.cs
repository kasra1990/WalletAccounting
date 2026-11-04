using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Results;

/// <summary>Represents an operation that can succeed or fail but does not return a value.</summary>
public readonly struct Result : IResultState
{
    /// <summary>Gets whether the operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>Gets whether the operation failed.</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>Gets the failure reason; throws when the result is successful to prevent invalid access.</summary>
    public Error Error => IsFailure ? _error : throw new InvalidOperationException("Success result has no error.");

    // Stores the failure reason; successful results use Error.None internally.
    private readonly Error _error;

    /// <summary>Initializes the result's success flag and associated error state.</summary>
    /// <param name="isSuccess">True when the operation succeeded.</param>
    /// <param name="error">The failure details, or Error.None for success.</param>
    private Result(bool isSuccess, Error error)
    {
        IsSuccess = isSuccess;
        _error = error;
    }

    /// <summary>Creates a successful result for operations with no return value.</summary>
    public static Result Success() => new(true, Error.None);

    /// <summary>Creates a failed result and rejects Error.None so every failure has a real reason.</summary>
    /// <param name="error">The error explaining why the operation failed.</param>
    public static Result Failure(Error error)
    {
        return error == Error.None
            ? throw new ArgumentException("Failure result must have an error.", nameof(error))
            : new Result(false, error);
    }


    /// <summary>Creates a successful result containing a value.</summary>
    /// <typeparam name="T">The type of the returned value.</typeparam>
    /// <param name="value">The value produced by the operation.</param>
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);

    /// <summary>Creates a failed result with a value type parameter.</summary>
    /// <typeparam name="T">The type the operation would have returned on success.</typeparam>
    /// <param name="error">The error explaining why the operation failed.</param>
    public static Result<T> Failure<T>(Error error) => Result<T>.Failure(error);

    /// <summary>Formats the result state and, for failures, its error for diagnostics.</summary>
    public override string ToString() => IsSuccess ? "Success" : $"Failure: {_error}";
}

/// <summary>Represents an operation that either returns a value or a structured error.</summary>
/// <typeparam name="T">The type of value returned when the operation succeeds.</typeparam>
public readonly struct Result<T> : IResultState
{
    /// <summary>Gets whether the operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>Gets whether the operation failed.</summary>
    public bool IsFailure => !IsSuccess;

    // Holds the value only for successful results; failed results use default(T).
    private readonly T _value;

    // Holds the error only for failed results.
    private readonly Error _error;

    /// <summary>Gets the successful value; throws when the result contains a failure.</summary>
    public T Value =>
        IsSuccess
            ? _value
            : throw new InvalidOperationException("Cannot access Value on a failure result.");

    /// <summary>Gets the failure details; throws when the result is successful.</summary>
    public Error Error =>
        IsFailure ? _error : throw new InvalidOperationException("Success result has no error.");

    /// <summary>Initializes the value, success state, and error state for the result.</summary>
    /// <param name="value">The value to retain for a successful result.</param>
    /// <param name="isSuccess">True when the operation succeeded.</param>
    /// <param name="error">The failure details, or the default value for success.</param>
    private Result(T value, bool isSuccess, Error error)
    {
        IsSuccess = isSuccess;
        _value = value;
        _error = error;
    }

    /// <summary>Creates a successful result containing a non-null value.</summary>
    /// <param name="value">The value produced by the operation.</param>
    public static Result<T> Success(T value)
    {
        return value is null 
            ? throw new ArgumentNullException(nameof(value)) 
            : new Result<T>(value, true, default!);
    }

    /// <summary>Creates a failed result and rejects Error.None so failures always explain their cause.</summary>
    /// <param name="error">The error explaining why the operation failed.</param>
    public static Result<T> Failure(Error error)
    {
        return error == Error.None 
            ? throw new ArgumentException("Failure result must have an error.", nameof(error)) 
            : new Result<T>(default!, false, error);
    }

    /// <summary>Converts this result to an untyped result when the caller no longer needs its value.</summary>
    public Result ToUntyped() => IsSuccess ? Result.Success() : Result.Failure(_error);

    /// <summary>Formats the result state and its value or error for diagnostics.</summary>
    public override string ToString() => IsSuccess ? $"Success: {_value}" : $"Failure: {_error}";

    /// <summary>Converts this typed result to a result that carries only success or failure.</summary>
    /// <param name="result">The typed result whose value should be discarded.</param>
    public static implicit operator Result(Result<T> result) =>
        result.IsSuccess ? Result.Success() : Result.Failure(result.Error);

    /// <summary>Allows a value to be returned as a successful result without an explicit factory call.</summary>
    /// <param name="value">The value to wrap in a successful result.</param>
    public static implicit operator Result<T>(T value) => Success(value);
}
