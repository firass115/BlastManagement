using BlastManagement.Application.Contracts;
using BlastManagement.Application.ReadModels;
using BlastManagement.Domain.Abstractions;
using BlastManagement.Domain.Enums;
using BlastManagement.Domain.Events;

namespace BlastManagement.Infrastructure.Projections;

public sealed class BlastProjection : IBlastProjection
{
    private readonly Dictionary<Guid, BlastReadModel> _blasts = [];

    public BlastReadModel? Get(Guid blastId)
    {
        return _blasts.GetValueOrDefault(blastId);
    }

    public void Apply(IDomainEvent domainEvent)
    {
        switch (domainEvent)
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
        }
    }

    private void Apply(BlastCreated e)
    {
        _blasts[e.AggregateId] = new BlastReadModel(
            e.AggregateId,
            e.Name,
            BlastStatus.Planned,
            null,
            []);
    }

    private void Apply(HoleAdded e)
    {
        if (!_blasts.TryGetValue(e.AggregateId, out var blast))
            return;

        var holes = blast.Holes.ToList();

        holes.Add(new HoleReadModel(
            e.HoleId,
            e.Name,
            HoleStatus.Planned,
            e.Position,
            e.Direction,
            e.Inclination));

        _blasts[e.AggregateId] = blast with
        {
            Status = BlastStatus.Loaded,
            Holes = holes
        };
    }

    private void Apply(HoleCharged e)
    {
        if (!_blasts.TryGetValue(e.AggregateId, out var blast))
            return;

        var holes = blast.Holes
            .Select(h => h.Id == e.HoleId
                ? h with { Status = HoleStatus.Charged }
                : h)
            .ToList();

        _blasts[e.AggregateId] = blast with
        {
            Holes = holes
        };
    }

    private void Apply(BlastFired e)
    {
        if (!_blasts.TryGetValue(e.AggregateId, out var blast))
            return;

        _blasts[e.AggregateId] = blast with
        {
            Status = BlastStatus.Blasted,
            DateBlasted = e.FiredAt
        };
    }
}