using BlastManagement.Domain.ValueObjects;

namespace BlastManagement.Application.Commands.AddHole
{
    public record AddHoleCommand(
    Guid BlastId,
    string Name,
    Position Position,
    double Direction,
    double Inclination
    );

}
