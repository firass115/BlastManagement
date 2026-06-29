using BlastManagement.Application.Abstractions;
using BlastManagement.Application.Contracts;
using BlastManagement.Domain.Aggregates;

namespace BlastManagement.Application.Commands.FireBlast
{
    public class FireBlastHandler(IEventStore eventStore, IDateTimeProvider dateTimeProvider)
    {
        public void Handle(FireBlastCommand command)
        {
            var events = eventStore.Load(command.BlastId);

            if (!events.Any())
                throw new KeyNotFoundException($"Blast '{command.BlastId}' was not found.");

            var blast = new Blast();
            blast.LoadFromHistory(events);

            blast.Fire(dateTimeProvider.UtcNow);

            eventStore.Append(
                blast.Id,
                blast.UncommittedEvents,
                blast.Version);

            blast.MarkChangesAsCommitted();
        }
    }
}
