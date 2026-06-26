using SharedKernel.Domain.Results;

namespace SharedKernel.Domain.ValueObjects;

public interface IValueObjectRules<T>
{
    static abstract Result<T> Validate(T value);
}