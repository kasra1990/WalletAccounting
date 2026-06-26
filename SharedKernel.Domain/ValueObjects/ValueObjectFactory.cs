using SharedKernel.Domain.Results;

namespace SharedKernel.Domain.ValueObjects;

public static class ValueObjectFactory
{
    public static Result<TVo> Create<TVo, T>(
        T value,
        Func<T, Result<T>> validate,
        Func<T, TVo> creator)
    {
        var result = validate(value);
        return result.IsFailure
            ? Result<TVo>.Failure(result.Error)
            : Result<TVo>.Success(creator(result.Value));
    }
}