using SharedKernel.Domain.Results;

namespace SharedKernel.Domain.Rules.Invariant;

/// <summary>Marks domain objects that can validate their own always-required invariants.</summary>
public interface IHasInvariants
{
    /// <summary>Returns success when every invariant holds, or the first failure found.</summary>
    Result EnsureInvariants();
}
