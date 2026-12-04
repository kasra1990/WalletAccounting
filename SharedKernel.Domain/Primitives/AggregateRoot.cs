using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Exceptions;

namespace SharedKernel.Domain.Primitives;

/// <summary>Provides event collection, replay, and version tracking for aggregate roots.</summary>
/// <typeparam name="TId">The type of the aggregate identifier.</typeparam>
public abstract class AggregateRoot<TId> : EntityBase<TId>, IAggregateRoot
    where TId : notnull
{
    // Keeps events raised in memory until the persistence/application layer processes them.
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>Gets pending events so infrastructure can dispatch or persist them.</summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;

    /// <summary>Removes pending events after they have been processed.</summary>
    public void ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>Tracks how many events have been applied to this aggregate instance.</summary>
    public int Version { get; protected set; }

    /// <summary>Applies an event to this aggregate; each derived aggregate defines its own state changes.</summary>
    /// <param name="@event">The event whose state change must be applied.</param>
    protected abstract void Apply(IDomainEvent @event);

    /// <summary>Applies a new event, checks invariants, advances the version, and queues the event for processing.</summary>
    /// <param name="@event">The newly raised event.</param>
    protected void RaiseEvent(IDomainEvent @event)
    {
        // Update the aggregate's in-memory state from the same event that will be recorded.
        Apply(@event);
        // Reject a state change that leaves the aggregate inconsistent.
        // Keep the result so its error can be raised with domain-specific exception context.
        var invariantResult = EnsureInvariants();
        if (invariantResult.IsFailure) throw new DomainException(invariantResult.Error);

        Version++;
        _domainEvents.Add(@event);
    }

    /// <summary>Rebuilds aggregate state by applying historical events without queuing them as new events.</summary>
    /// <param name="events">Historical events in the order in which they occurred.</param>
    public void Replay(IEnumerable<IDomainEvent> events)
    {
        foreach (var @event in events)
        {
            // Reconstruct state and version from each event in the event stream.
            Apply(@event);
            Version++;
        }
    }
}
