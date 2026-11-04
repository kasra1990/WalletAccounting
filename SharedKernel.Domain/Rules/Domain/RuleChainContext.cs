using SharedKernel.Domain.Abstractions;

namespace SharedKernel.Domain.Rules.Domain;

/// <summary>Carries an entity and the current phase so a rule chain can enforce its required order.</summary>
/// <typeparam name="T">The entity type evaluated by the chain.</typeparam>
public sealed class RuleChainContext<T>
    where T : IEntity
{
    /// <summary>Gets the entity checked by each rule and changed by the final action.</summary>
    public T Entity { get; }

    /// <summary>Gets the most recently completed phase of rule evaluation.</summary>
    public RuleChainPhase Phase { get; private set; }

    /// <summary>Creates a context for an entity and marks it as not yet checked.</summary>
    /// <param name="entity">The entity to carry through the rule chain.</param>
    public RuleChainContext(T entity)
    {
        Entity = entity;
        Phase = RuleChainPhase.None;
    }

    /// <summary>Records that transition rules have passed.</summary>
    public void MarkTransitionChecked() => Phase = RuleChainPhase.TransitionChecked;

    /// <summary>Records that business rules have passed.</summary>
    public void MarkBusinessChecked() => Phase = RuleChainPhase.BusinessChecked;

    /// <summary>Records that the chain has passed its validation gate.</summary>
    public void MarkValidationChecked() => Phase = RuleChainPhase.ValidationChecked;

    /// <summary>Records that the final state-changing action has completed.</summary>
    public void MarkCompleteChecked() => Phase = RuleChainPhase.CompleteChecked;
}
