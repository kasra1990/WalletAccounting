using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Results;

public static class ResultExtensions
{

    public static Result<TIn> Ensure<TIn>(
        this Result<TIn> result,
        Func<TIn, bool> predicate,
        Error error
    )
    {
        if (result.IsFailure)
            return result;

        return predicate(result.Value) ? result : Result<TIn>.Failure(error);
    }

 
    public static Result<TOut> Bind<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, Result<TOut>> next
    ) => result.IsSuccess ? next(result.Value) : Result<TOut>.Failure(result.Error);


    public static Result<TOut> Map<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> map) =>
        result.IsSuccess
            ? Result<TOut>.Success(map(result.Value))
            : Result<TOut>.Failure(result.Error);

 
    public static Result<TIn> Tap<TIn>(this Result<TIn> result, Action<TIn> action)
    {
        if (result.IsFailure)
            return result;
        action(result.Value);
        return result;
    }
    
    public static TOut Match<TOut, T>(
        this Result<T> result,
        Func<T, TOut> onSuccess,
        Func<Error, TOut> onFailure
    ) => result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);
    

    public static Result<T> ToResult<T>(this Result result, T value) =>
        result.IsSuccess ? Result<T>.Success(value) : Result<T>.Failure(result.Error);

 
    public static Result ToResult<T>(this Result<T> result) =>
        result.IsSuccess ? Result.Success() : Result.Failure(result.Error);
}