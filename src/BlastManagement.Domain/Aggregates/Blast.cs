using BlastManagement.Domain.Abstractions;
using BlastManagement.Domain.Enums;
using BlastManagement.Domain.Events;
using BlastManagement.Domain.Exceptions;
using BlastManagement.Domain.ValueObjects;

namespace BlastManagement.Domain.Aggregates
{
    public sealed class Blast : AggregateRoot
    {
        private readonly List<Hole> _holes = [];

        public string Name { get; private set; } = string.Empty;
        public DateTimeOffset? DateBlasted { get; private set; }
        public BlastStatus Status { get; private set; }

        public IReadOnlyCollection<Hole> Holes => _holes.AsReadOnly();

        public static Blast Create(Guid blastId, string name, DateTimeOffset now)
        {
            if (blastId == Guid.Empty)
                throw new DomainException("Blast id is required.");

            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Blast name is required.");

            var blast = new Blast();

            blast.RaiseEvent(new BlastCreated(
                blastId,
                name.Trim(),
                now
            ));

            return blast;
        }

        public void AddHole(
            Guid holeId,
            string name,
            Position position,
            double direction,
            double inclination,
            DateTimeOffset now)
        {
            if (Status == BlastStatus.Blasted)
                throw new DomainException("Cannot add a hole to a blasted blast.");

            if (holeId == Guid.Empty)
                throw new DomainException("Hole id is required.");

            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Hole name is required.");

            if (_holes.Any(h => h.Id == holeId))
                throw new DomainException("Hole already exists.");

            if (direction is < 0 or > 360)
                throw new DomainException("Direction must be between 0 and 360 degrees.");

            RaiseEvent(new HoleAdded(
                Id,
                holeId,
                name.Trim(),
                position,
                direction,
                inclination,
                now
            ));
        }

        public void ChargeHole(Guid holeId, DateTimeOffset now)
        {
            var hole = GetHole(holeId);

            if (hole.Status is HoleStatus.Charged or HoleStatus.Ready)
                throw new DomainException("Hole is already Charged or Ready.");

            RaiseEvent(new HoleCharged(
                Id,
                holeId,
                now
            ));
        }

        public void Fire(DateTimeOffset now)
        {
            if (Status == BlastStatus.Blasted)
                throw new DomainException("Blast is already fired.");

            if (_holes.Count == 0)
                throw new DomainException("Cannot fire a blast without holes.");

            if (_holes.Any(h => h.Status is not (HoleStatus.Charged or HoleStatus.Ready)))
                throw new DomainException("All holes must be Charged or Ready before firing.");

            RaiseEvent(new BlastFired(
                Id,
                now,
                now
            ));
        }

        protected override void ApplyEvent(IDomainEvent @event)
        {
            switch (@event)
            {
                case BlastCreated e:
                    Apply(e);
                    break;

                case HoleAdded e:
                    Apply(e);
                    break;

                case HoleCharged e:
                    Apply(e);
                    break;

                case BlastFired e:
                    Apply(e);
                    break;

                default:
                    throw new NotSupportedException($"Unsupported event: {@event.GetType().Name}");
            }
        }

        private void Apply(BlastCreated @event)
        {
            Id = @event.AggregateId;
            Name = @event.Name;
            Status = BlastStatus.Planned;
        }

        private void Apply(HoleAdded @event)
        {
            _holes.Add(Hole.From(@event));
            Status = BlastStatus.Loaded;
        }

        private void Apply(HoleCharged @event)
        {
            GetHole(@event.HoleId).Apply(@event);
        }

        private void Apply(BlastFired @event)
        {
            Status = BlastStatus.Blasted;
            DateBlasted = @event.FiredAt;
        }

        private Hole GetHole(Guid holeId)
        {
            var hole = _holes.SingleOrDefault(h => h.Id == holeId);

            if (hole is null)
                throw new DomainException("Hole not found.");

            return hole;
        }
    }
}
