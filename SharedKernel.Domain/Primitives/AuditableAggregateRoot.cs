using SharedKernel.Domain.Abstractions;

namespace SharedKernel.Domain.Primitives;

/// <summary>Adds creation and modification metadata to an aggregate root.</summary>
/// <typeparam name="TId">The type of the aggregate identifier.</typeparam>
public abstract class AuditableAggregateRoot<TId> : AggregateRoot<TId>, IAuditable
    where TId : IEquatable<TId>
{
    /// <summary>Gets or sets the creator identity; the derived aggregate or infrastructure supplies it.</summary>
    public string? CreatedBy { get; protected set; }

    /// <summary>Gets or sets the UTC creation time.</summary>
    public DateTime CreatedOnUtc { get; protected set; }

    /// <summary>Gets or sets the identity of the most recent modifier, when known.</summary>
    public string? ModifiedBy { get; protected set; }

    /// <summary>Gets or sets the UTC time of the latest modification, or null before the first modification.</summary>
    public DateTime? ModifiedOnUtc { get; protected set; }
}
