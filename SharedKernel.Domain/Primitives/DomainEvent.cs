using SharedKernel.Domain.Abstractions;

namespace SharedKernel.Domain.Primitives;

public abstract record DomainEvent(object AggregateId, int AggregateVersion) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}