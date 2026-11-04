using SharedKernel.Domain.Abstractions;

namespace SharedKernel.Domain.Primitives;

/// <summary>Base record for domain events, supplying a unique event id and occurrence timestamp.</summary>
/// <param name="AggregateId">The identity of the aggregate whose state change produced the event.</param>
/// <param name="AggregateVersion">The aggregate version associated with the event.</param>
public abstract record DomainEvent(object AggregateId, int AggregateVersion) : IDomainEvent
{
    /// <summary>Gets a new identifier so this event instance can be uniquely tracked.</summary>
    public Guid EventId { get; } = Guid.NewGuid();

    /// <summary>Gets the UTC time at which this event object was created.</summary>
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
