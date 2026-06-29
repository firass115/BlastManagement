using BlastManagement.Domain.ValueObjects;

namespace BlastManagement.Api.Contracts.Requests
{
    public sealed record AddHoleRequest(
    string Name,
    Position Position,
    double Direction,
    double Inclination
);
}
