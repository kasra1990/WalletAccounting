using SharedKernel.Domain.Results;

namespace SharedKernel.Domain.Rules.Invariant;

public interface IHasInvariants
{
    Result EnsureInvariants();
}
