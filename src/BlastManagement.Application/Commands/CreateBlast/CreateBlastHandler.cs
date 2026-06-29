using BlastManagement.Application.Abstractions;
using BlastManagement.Application.Contracts;
using BlastManagement.Domain.Aggregates;

namespace BlastManagement.Application.Commands.CreateBlast
{
    public class CreateBlastHandler(IEventStore eventStore,
        IGuidProvider guidProvider,
        IDateTimeProvider dateTimeProvider)
    {
        public Guid Handle(CreateBlastCommand command)
        {
            var blastId = guidProvider.NewGuid();
            var now = dateTimeProvider.UtcNow;

            var blast = Blast.Create(
                blastId,
                command.Name,
                now);

            eventStore.Append(
                blast.Id,
                blast.UncommittedEvents,
                expectedVersion: -1);

            blast.MarkChangesAsCommitted();

            return blast.Id;
        }
    }
}
