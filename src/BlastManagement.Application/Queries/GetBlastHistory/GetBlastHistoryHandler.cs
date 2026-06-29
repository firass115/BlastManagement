using BlastManagement.Application.Abstractions;
using BlastManagement.Application.DTOs;
using BlastManagement.Domain.Abstractions;
using BlastManagement.Domain.Events;

namespace BlastManagement.Application.Queries.GetBlastHistory
{
    public class GetBlastHistoryHandler(IEventStore eventStore)
    {
        public IReadOnlyList<DomainEventDto> Handle(GetBlastHistoryQuery query)
        {
            var events = eventStore.Load(query.BlastId);

            if (!events.Any())
                throw new KeyNotFoundException($"Blast '{query.BlastId}' was not found.");

            return events
            .Select(ToDto)
            .ToList();
        }

        private static DomainEventDto ToDto(IDomainEvent domainEvent)
        {
            return domainEvent switch
            {
                BlastCreated e => new DomainEventDto(
                    nameof(BlastCreated),
                    e.AggregateId,
                    e.OccurredOn,
                    new
                    {
                        e.Name
                    }),

                HoleAdded e => new DomainEventDto(
                    nameof(HoleAdded),
                    e.AggregateId,
                    e.OccurredOn,
                    new
                    {
                        e.HoleId,
                        e.Name,
                        e.Position,
                        e.Direction,
                        e.Inclination
                    }),

                HoleCharged e => new DomainEventDto(
                    nameof(HoleCharged),
                    e.AggregateId,
                    e.OccurredOn,
                    new
                    {
                        e.HoleId
                    }),

                BlastFired e => new DomainEventDto(
                    nameof(BlastFired),
                    e.AggregateId,
                    e.OccurredOn,
                    new
                    {
                        e.FiredAt
                    }),

                _ => throw new NotSupportedException($"No mapper defined for {domainEvent.GetType().Name}.")
            };
        }
    }
}
