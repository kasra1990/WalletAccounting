using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Results;

/// <summary>Exposes the common success or failure state shared by typed and untyped results.</summary>
public interface IResultState
{
    /// <summary>Gets whether the operation completed successfully.</summary>
    bool IsSuccess { get; }

    /// <summary>Gets whether the operation failed.</summary>
    bool IsFailure { get; }

    /// <summary>Gets the failure details; accessing this property on success is invalid.</summary>
    Error Error { get; }
}
