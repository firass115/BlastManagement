namespace BlastManagement.Domain.Abstractions
{
    /// <summary>
    /// Base class for aggregates. Manages uncommitted events.
    /// Version management is handled exclusively at the store level.
    /// </summary>
    public abstract class AggregateRoot
    {
        private readonly List<IDomainEvent> _uncommittedEvents = [];
        public int Version { get; private set; } = -1;

        public Guid Id { get; protected set; }

        public IReadOnlyCollection<IDomainEvent> UncommittedEvents =>
            _uncommittedEvents.AsReadOnly();

        protected void RaiseEvent(IDomainEvent @event)
        {
            ApplyEvent(@event);
            _uncommittedEvents.Add(@event);
        }

        protected abstract void ApplyEvent(IDomainEvent @event);

        public void MarkChangesAsCommitted()
        {
            Version += _uncommittedEvents.Count;
            _uncommittedEvents.Clear();
        }

        public void LoadFromHistory(IEnumerable<IDomainEvent> events)
        {
            foreach (var @event in events)
            {
                ApplyEvent(@event);
                Version++;
            }
        }
    }
}
