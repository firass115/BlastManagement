using BlastManagement.Domain.Abstractions;

namespace BlastManagement.Domain.Events
{
    public sealed record HoleCharged(
        Guid AggregateId,
        Guid HoleId,
        DateTimeOffset OccurredOn) : IDomainEvent;
}
