using SharedKernel.Domain.Abstractions;

namespace SharedKernel.Domain.Rules.Invariant;

public readonly struct InvariantChain
{
    public static InvariantBuilder<TEntity> For<TEntity>(TEntity entity) where TEntity : IEntity => new(entity);
}
