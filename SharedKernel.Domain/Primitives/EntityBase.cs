using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Results;
using SharedKernel.Domain.Rules;
using SharedKernel.Domain.Rules.Invariant;

namespace SharedKernel.Domain.Primitives;

/// <summary>Provides identity-based equality and invariant validation for domain entities.</summary>
/// <typeparam name="TId">The type of the entity identifier.</typeparam>
public abstract class EntityBase<TId> : IEntity<TId>, IHasInvariants
    where TId : notnull
{
    /// <summary>Gets the stable entity identifier; derived entities control when it is assigned.</summary>
    public TId Id { get; protected set; } = default!;

    /// <summary>Compares entities by exact runtime type and identifier rather than by object reference.</summary>
    /// <param name="obj">The object to compare with this entity.</param>
    /// <returns>True when both objects are the same entity type and have the same identifier.</returns>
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

        // The runtime type check above makes this cast safe and lets equality compare stable identity.
        var entity = (EntityBase<TId>)obj;

        return Id.Equals(entity.Id);
    }

    /// <summary>Creates a hash from the same type-and-identifier values used by <see cref="Equals(object?)"/>.</summary>
    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    /// <summary>Checks the invariants that must remain true for this entity.</summary>
    public abstract Result EnsureInvariants();
}
