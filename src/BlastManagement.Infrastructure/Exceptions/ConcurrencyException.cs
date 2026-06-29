namespace BlastManagement.Infrastructure.Exceptions
{
    /// <summary>
    /// Thrown when an optimistic concurrency conflict occurs during event store updates.
    /// Provides version information for debugging and retry logic.
    /// </summary>
    public sealed class ConcurrencyException : Exception
    {
        /// <summary>
        /// Gets the aggregate ID that experienced the concurrency conflict.
        /// </summary>
        public Guid AggregateId { get; }

        /// <summary>
        /// Gets the expected stream version when the update was attempted.
        /// </summary>
        public int ExpectedVersion { get; }

        /// <summary>
        /// Gets the actual current version in the store.
        /// </summary>
        public int ActualVersion { get; }

        public ConcurrencyException(Guid aggregateId, int expectedVersion, int actualVersion)
            : base($"Concurrency conflict for aggregate '{aggregateId}'. " +
                   $"Expected version: {expectedVersion}, actual version: {actualVersion}.")
        {
            AggregateId = aggregateId;
            ExpectedVersion = expectedVersion;
            ActualVersion = actualVersion;
        }
    }
}
