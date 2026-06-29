using BlastManagement.Domain.Abstractions;

namespace BlastManagement.Domain.Events
{
    public sealed record BlastCreated(
        Guid AggregateId,
        string Name,
        DateTimeOffset OccurredOn) : IDomainEvent;
}
