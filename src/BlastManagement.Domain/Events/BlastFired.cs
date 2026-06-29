using BlastManagement.Domain.Abstractions;

namespace BlastManagement.Domain.Events
{
    public sealed record BlastFired(
        Guid AggregateId,
        DateTimeOffset OccurredOn,
        DateTimeOffset FiredAt) : IDomainEvent;
}
