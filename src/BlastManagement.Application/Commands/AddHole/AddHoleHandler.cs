using BlastManagement.Application.Abstractions;
using BlastManagement.Application.Contracts;
using BlastManagement.Domain.Aggregates;

namespace BlastManagement.Application.Commands.AddHole
{
    public class AddHoleHandler(IEventStore eventStore, 
            IGuidProvider guidProvider,
            IDateTimeProvider dateTimeProvider)
    {
        public Guid Handle(AddHoleCommand command)
        {
            var events = eventStore.Load(command.BlastId);

            if (!events.Any())
                throw new KeyNotFoundException($"Blast '{command.BlastId}' was not found.");

            var blast = new Blast();
            blast.LoadFromHistory(events);

            var holeId = guidProvider.NewGuid();
            var now = dateTimeProvider.UtcNow;

            blast.AddHole(
                holeId,
                command.Name,
                command.Position,
                command.Direction,
                command.Inclination,
                now);

            eventStore.Append(
                blast.Id,
                blast.UncommittedEvents,
                blast.Version);

            blast.MarkChangesAsCommitted();
            return holeId;
        }
    }
}
