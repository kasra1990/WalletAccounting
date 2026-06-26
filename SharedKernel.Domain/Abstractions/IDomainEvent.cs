namespace SharedKernel.Domain.Abstractions;

public interface IDomainEvent
{
    Guid EventId { get; }
    object AggregateId { get; }
    int AggregateVersion { get; }
    DateTime OccurredOnUtc { get; }
}