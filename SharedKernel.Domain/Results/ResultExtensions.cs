using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Results;

/// <summary>Provides composable operations for chaining work while propagating failures automatically.</summary>
public static class ResultExtensions
{
    extension<TIn>(Result<TIn> result)
    {
        /// <summary>Checks a successful value against a predicate and replaces it with the supplied error if rejected.</summary>
        /// <param name="result">The prior result whose successful value is being checked.</param>
        /// <param name="predicate">The condition that the successful value must satisfy.</param>
        /// <param name="error">The failure to return when the condition is false.</param>
        /// <returns>The original result when successful and valid, or a failed result.</returns>
        public  Result<TIn> Ensure(
            Func<TIn, bool> predicate,
            Error error
        )
        {
            if (result.IsFailure)
                return result;

            return predicate(result.Value) ? result : Result<TIn>.Failure(error);
        } 
    }
 

 
    /// <summary>Runs the next result-producing operation only on success and carries earlier failures forward.</summary>
    /// <param name="result">The prior operation's result.</param>
    /// <param name="next">The next operation to run with a successful value.</param>
    public static Result<TOut> Bind<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, Result<TOut>> next
    ) => result.IsSuccess ? next(result.Value) : Result<TOut>.Failure(result.Error);


    /// <summary>Transforms a successful value while preserving any existing failure.</summary>
    /// <param name="result">The prior operation's result.</param>
    /// <param name="map">The conversion to apply to a successful value.</param>
    public static Result<TOut> Map<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> map) =>
        result.IsSuccess
            ? Result<TOut>.Success(map(result.Value))
            : Result<TOut>.Failure(result.Error);

 
    /// <summary>Runs a side effect for a successful value and returns the original result unchanged.</summary>
    /// <param name="result">The prior operation's result.</param>
    /// <param name="action">The side effect to run when the result is successful.</param>
    public static Result<TIn> Tap<TIn>(this Result<TIn> result, Action<TIn> action)
    {
        if (result.IsFailure)
            return result;
        action(result.Value);
        return result;
    }
    
    /// <summary>Handles success and failure through separate functions and returns their common output type.</summary>
    /// <param name="result">The result whose state selects one of the handlers.</param>
    /// <param name="onSuccess">The function to run with the successful value.</param>
    /// <param name="onFailure">The function to run with the failure error.</param>
    public static TOut Match<TOut, T>(
        this Result<T> result,
        Func<T, TOut> onSuccess,
        Func<Error, TOut> onFailure
    ) => result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);
    

    /// <summary>Adds a value to a successful untyped result or propagates its error.</summary>
    /// <param name="result">The untyped operation result.</param>
    /// <param name="value">The value to include when the operation succeeded.</param>
    public static Result<T> ToResult<T>(this Result result, T value) =>
        result.IsSuccess ? Result<T>.Success(value) : Result<T>.Failure(result.Error);

 
    /// <summary>Removes a successful value while preserving whether the operation succeeded or failed.</summary>
    /// <param name="result">The typed operation result to convert.</param>
    public static Result ToResult<T>(this Result<T> result) =>
        result.IsSuccess ? Result.Success() : Result.Failure(result.Error);
}
