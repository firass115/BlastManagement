namespace BlastManagement.Application.Contracts
{
    public interface IDateTimeProvider
    {
        DateTimeOffset UtcNow { get; }
    }
}
