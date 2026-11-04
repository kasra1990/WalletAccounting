namespace SharedKernel.Domain.Abstractions;

/// <summary>Defines the metadata needed to identify, order, and timestamp a domain event.</summary>
public interface IDomainEvent
{
    /// <summary>Gets the unique identifier of this event instance.</summary>
    Guid EventId { get; }

    /// <summary>Gets the identifier of the aggregate whose state change produced this event.</summary>
    object AggregateId { get; }

    /// <summary>Gets the aggregate version associated with this event.</summary>
    int AggregateVersion { get; }

    /// <summary>Gets the UTC time when this event occurred.</summary>
    DateTime OccurredOnUtc { get; }
}
