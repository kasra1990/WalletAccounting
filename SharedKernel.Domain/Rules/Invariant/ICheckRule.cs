using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Rules.Domain;

namespace SharedKernel.Domain.Rules.Invariant;

/// <summary>Defines an invariant or business check that can reject an entity with a structured error.</summary>
/// <typeparam name="TEntity">The entity type this rule can inspect.</typeparam>
public interface ICheckRule<in TEntity> : IRule
    where TEntity : IEntity
{
    /// <summary>Checks whether the supplied entity violates this rule.</summary>
    /// <param name="entity">The entity state to inspect.</param>
    /// <returns>True when the rule is violated; otherwise false.</returns>
    bool IsBroken(TEntity entity);
}
