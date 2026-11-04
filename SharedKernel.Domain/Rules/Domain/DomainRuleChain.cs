using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Results;

namespace SharedKernel.Domain.Rules.Domain;

/// <summary>Starts a staged rule chain for an entity before changes are applied to it.</summary>
public readonly struct DomainRuleChain
{
    /// <summary>Creates an initial context that carries the entity through transition and business checks.</summary>
    /// <typeparam name="T">The entity type being checked.</typeparam>
    /// <param name="entity">The entity whose rules will be evaluated.</param>
    public static Result<RuleChainContext<T>> For<T>(T entity)
        where T : IEntity => Result.Success(new RuleChainContext<T>(entity));
}
