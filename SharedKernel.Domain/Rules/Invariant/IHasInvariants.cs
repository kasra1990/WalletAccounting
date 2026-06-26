using SharedKernel.Domain.Results;

namespace SharedKernel.Domain.Rules;

public interface IHasInvariants
{
    Result EnsureInvariants();
}
