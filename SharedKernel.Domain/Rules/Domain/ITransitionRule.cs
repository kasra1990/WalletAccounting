namespace SharedKernel.Domain.Rules.Domain;

/// <summary>Defines a rule that decides whether an entity may move to another state.</summary>
/// <typeparam name="T">The entity type whose state transition is being checked.</typeparam>
public interface ITransitionRule<in T> : IRule
{
    /// <summary>Checks whether the requested transition is allowed for the supplied entity.</summary>
    /// <param name="entity">The current entity state to inspect.</param>
    /// <returns>True when the transition is allowed; otherwise false.</returns>
    bool CanTransition(T entity);
}
