namespace BlastManagement.Domain.Abstractions
{
    /// <summary>
    /// Represents a domain event with stream versioning support.
    /// </summary>
    public interface IDomainEvent
    {
        /// <summary>
        /// Gets the aggregate ID that this event belongs to.
        /// </summary>
        Guid AggregateId { get; }

        /// <summary>
        /// Gets the timestamp when this event occurred.
        /// </summary>
        DateTimeOffset OccurredOn { get; }
    }
}
