using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Rules.Domain;

namespace SharedKernel.Domain.Rules.Invariant;

public interface ICheckRule<in TEntity> : IRule
    where TEntity : IEntity
{
    bool IsBroken(TEntity entity);
}