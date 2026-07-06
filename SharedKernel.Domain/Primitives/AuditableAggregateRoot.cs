using SharedKernel.Domain.Abstractions;

namespace SharedKernel.Domain.Primitives;

public abstract class AuditableAggregateRoot<TId> : AggregateRoot<TId>, IAuditable
    where TId : IEquatable<TId>
{
    public string? CreatedBy { get; protected set; }
    public DateTime CreatedOnUtc { get; protected set; }
    public string? ModifiedBy { get; protected set; }
    public DateTime? ModifiedOnUtc { get; protected set; }
}
