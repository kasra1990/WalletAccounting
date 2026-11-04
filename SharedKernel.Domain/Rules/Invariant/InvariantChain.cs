using SharedKernel.Domain.Abstractions;

namespace SharedKernel.Domain.Rules.Invariant;

/// <summary>Provides the entry point for building an invariant check chain for an entity.</summary>
public readonly struct InvariantChain
{
    /// <summary>Creates an invariant builder for the supplied entity.</summary>
    /// <typeparam name="TEntity">The entity type being validated.</typeparam>
    /// <param name="entity">The entity whose invariants must hold.</param>
    public static InvariantBuilder<TEntity> For<TEntity>(TEntity entity) where TEntity : IEntity => new(entity);
}
