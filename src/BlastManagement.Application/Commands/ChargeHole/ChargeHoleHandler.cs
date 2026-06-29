using BlastManagement.Application.Abstractions;
using BlastManagement.Application.Contracts;
using BlastManagement.Domain.Aggregates;

namespace BlastManagement.Application.Commands.ChargeHole
{
    public class ChargeHoleHandler(IEventStore eventStore, IDateTimeProvider dateTimeProvider)
    {
        public void Handle(ChargeHoleCommand command)
        {
            var events = eventStore.Load(command.BlastId);

            if (!events.Any())
                throw new KeyNotFoundException($"Blast '{command.BlastId}' was not found.");

            var blast = new Blast();
            blast.LoadFromHistory(events);

            blast.ChargeHole(
                command.HoleId,
                dateTimeProvider.UtcNow);

            eventStore.Append(
                blast.Id,
                blast.UncommittedEvents,
                blast.Version);

            blast.MarkChangesAsCommitted();
        }
    }
}
