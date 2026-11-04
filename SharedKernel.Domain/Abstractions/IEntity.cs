namespace SharedKernel.Domain.Abstractions;


/// <summary>Marker interface used by shared domain rules that accept any entity type.</summary>
public interface IEntity
{
}

/// <summary>Defines an entity with a stable, read-only identifier of type <typeparamref name="TId"/>.</summary>
/// <typeparam name="TId">The non-null type used to identify the entity.</typeparam>
public interface IEntity<out TId> : IEntity
    where TId : notnull
{
    /// <summary>Gets the entity's identity, which is used to distinguish it from other instances.</summary>
    TId Id { get; }
}
