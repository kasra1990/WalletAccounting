using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Results;

public readonly struct Result : IResultState
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error => IsFailure ? _error : throw new InvalidOperationException("Success result has no error.");
    private readonly Error _error;

    private Result(bool isSuccess, Error error)
    {
        IsSuccess = isSuccess;
        _error = error;
    }

    public static Result Success() => new(true, Error.None);

    public static Result Failure(Error error)
    {
        return error == Error.None
            ? throw new ArgumentException("Failure result must have an error.", nameof(error))
            : new Result(false, error);
    }


    public static Result<T> Success<T>(T value) => Result<T>.Success(value);

    public static Result<T> Failure<T>(Error error) => Result<T>.Failure(error);

    public override string ToString() => IsSuccess ? "Success" : $"Failure: {_error}";
}

public readonly struct Result<T> : IResultState
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    private readonly T _value;
    private readonly Error _error;

    public T Value =>
        IsSuccess
            ? _value
            : throw new InvalidOperationException("Cannot access Value on a failure result.");

    public Error Error =>
        IsFailure ? _error : throw new InvalidOperationException("Success result has no error.");

    private Result(T value, bool isSuccess, Error error)
    {
        IsSuccess = isSuccess;
        _value = value;
        _error = error;
    }

    public static Result<T> Success(T value)
    {
        return value is null 
            ? throw new ArgumentNullException(nameof(value)) 
            : new Result<T>(value, true, default!);
    }

    public static Result<T> Failure(Error error)
    {
        return error == Error.None 
            ? throw new ArgumentException("Failure result must have an error.", nameof(error)) 
            : new Result<T>(default!, false, error);
    }

    public Result ToUntyped() => IsSuccess ? Result.Success() : Result.Failure(_error);

    public override string ToString() => IsSuccess ? $"Success: {_value}" : $"Failure: {_error}";

    public static implicit operator Result(Result<T> result) =>
        result.IsSuccess ? Result.Success() : Result.Failure(result.Error);

    public static implicit operator Result<T>(T value) => Success(value);
}