using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules;
using SharedKernel.Domain.Rules.Invariant;

namespace SharedKernel.Domain.Primitives;

public abstract class EntityBase<TId> : IEntity<TId>, IHasInvariants
    where TId : notnull
{
    public TId Id { get; protected set; } = default!;

    public override bool Equals(object? obj)
    {
        if (obj is null)
        {
            return false;
        }

        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (GetType() != obj.GetType())
        {
            return false;
        }

        var entity = (EntityBase<TId>)obj;

        return Id.Equals(entity.Id);
    }

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);
    public abstract Result EnsureInvariants();
}