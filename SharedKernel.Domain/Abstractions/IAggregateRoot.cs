namespace SharedKernel.Domain.Abstractions;

/// <summary>Marks an entity as an aggregate root so persistence can treat it as the boundary for domain events.</summary>
public interface IAggregateRoot
{
    /// <summary>Gets the domain events raised since the aggregate was loaded or its events were cleared.</summary>
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    /// <summary>Clears pending events after the application has processed them.</summary>
    void ClearDomainEvents(); 
}
