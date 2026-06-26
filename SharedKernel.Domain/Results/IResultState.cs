using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Results;

public interface IResultState
{
    bool IsSuccess { get; }
    bool IsFailure { get; }
    Error Error { get; }
}