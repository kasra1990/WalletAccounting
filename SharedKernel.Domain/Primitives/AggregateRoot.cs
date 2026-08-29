using SharedKernel.Domain.Abstractions;
using SharedKernel.Domain.Exceptions;

namespace SharedKernel.Domain.Primitives;

public abstract class AggregateRoot<TId> : EntityBase<TId>, IAggregateRoot
    where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;

    public void ClearDomainEvents() => _domainEvents.Clear();

    protected int Version { get; set; }

    protected abstract void Apply(IDomainEvent @event);

    protected void RaiseEvent(IDomainEvent @event)
    {
        Apply(@event);
        var invariantResult = EnsureInvariants();
        if (invariantResult.IsFailure) throw new DomainException(invariantResult.Error);

        Version++;
        _domainEvents.Add(@event);
    }

    public void Replay(IEnumerable<IDomainEvent> events)
    {
        foreach (var @event in events)
        {
            Apply(@event);
            Version++;
        }
    }
}