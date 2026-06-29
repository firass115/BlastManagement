using BlastManagement.Domain.Enums;
using BlastManagement.Domain.Events;
using BlastManagement.Domain.ValueObjects;

namespace BlastManagement.Domain.Aggregates
{
    public sealed class Hole
    {
        public Guid Id { get; private set; }
        public Guid BlastId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public Position Position { get; private set; } = new(0, 0, 0);
        public double Direction { get; private set; }
        public double Inclination { get; private set; }
        public HoleStatus Status { get; private set; }

        private Hole() { }

        internal static Hole From(HoleAdded @event)
        {
            return new Hole
            {
                Id = @event.HoleId,
                BlastId = @event.AggregateId,
                Name = @event.Name,
                Position = @event.Position,
                Direction = @event.Direction,
                Inclination = @event.Inclination,
                Status = HoleStatus.Planned
            };
        }

        internal void Apply(HoleCharged @event)
        {
            if (@event.HoleId != Id)
                return;

            Status = HoleStatus.Charged;
        }
    }
}
