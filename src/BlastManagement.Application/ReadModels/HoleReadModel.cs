using BlastManagement.Domain.Enums;
using BlastManagement.Domain.ValueObjects;

namespace BlastManagement.Application.ReadModels
{
    public sealed record HoleReadModel(
     Guid Id,
     string Name,
     HoleStatus Status,
     Position Position,
     double Direction,
     double Inclination);
}
