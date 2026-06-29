using BlastManagement.Domain.Abstractions;

namespace BlastManagement.Application.Abstractions
{
    /// <summary>
    /// Defines the contract for persisting and retrieving domain events with version control.
    /// </summary>
    public interface IEventStore
    {
        /// <summary>
        /// Retrieves all events for an aggregate.
        /// </summary>
        /// <param name="aggregateId">The aggregate ID.</param>
        /// <returns>Collection of events in order, empty if aggregate doesn't exist.</returns>
        IReadOnlyList<IDomainEvent> Load(Guid aggregateId);

        /// <summary>
        /// Appends events to a stream with optimistic concurrency control.
        /// </summary>
        /// <param name="aggregateId">The aggregate ID.</param>
        /// <param name="events">The events to append.</param>
        /// <param name="expectedVersion">The expected stream version. Use 0 for new aggregates.</param>
        /// <returns>The new stream version after append.</returns>
        /// <exception cref="ConcurrencyException">Thrown if expected version doesn't match the current version.</exception>
        void Append(
            Guid aggregateId,
            IReadOnlyCollection<IDomainEvent> events,
            int expectedVersion);
    }
}
