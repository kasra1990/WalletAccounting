using SharedKernel.Domain.Errors;

namespace SharedKernel.Domain.Rules.Domain;

/// <summary>Base contract for domain rules and the error they report when a rule is violated.</summary>
public interface IRule
{
    /// <summary>Gets the error that explains why this rule rejected an entity or transition.</summary>
    Error Error { get; }
}
