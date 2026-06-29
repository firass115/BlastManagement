using BlastManagement.Application.Abstractions;
using BlastManagement.Application.Contracts;
using BlastManagement.Domain.Abstractions;
using BlastManagement.Infrastructure.Exceptions;

namespace BlastManagement.Infrastructure.EventStore
{
    public class InMemoryEventStore(IBlastProjection projection) : IEventStore
    {
        private readonly Dictionary<Guid, List<IDomainEvent>> _streams = new();

        public void Append(Guid aggregateId, IReadOnlyCollection<IDomainEvent> events, int expectedVersion)
        {
            if (!_streams.TryGetValue(aggregateId, out var stream))
            {
                stream = [];
                _streams[aggregateId] = stream;
            }

            var currentVersion = stream.Count - 1;

            if (currentVersion != expectedVersion)
                throw new ConcurrencyException(aggregateId, expectedVersion, currentVersion);

            stream.AddRange(events);

            foreach (var domainEvent in events)
                projection.Apply(domainEvent);
        }

        public IReadOnlyList<IDomainEvent> Load(Guid aggregateId)
        {
            if (!_streams.TryGetValue(aggregateId, out var stream))
            {
                return Array.Empty<IDomainEvent>();
            }

            return stream;
        }
    }
}
