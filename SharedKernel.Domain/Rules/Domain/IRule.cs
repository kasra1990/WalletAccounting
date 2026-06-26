using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Rules.Domain;

public interface IRule
{
    Error Error { get; }
}