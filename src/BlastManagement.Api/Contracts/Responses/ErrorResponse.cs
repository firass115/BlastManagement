namespace BlastManagement.Api.Contracts.Responses;

public record ErrorResponse(
    string Message,
    string Code,
    int StatusCode,
    DateTime Timestamp = default)
{
    public DateTime Timestamp { get; } = Timestamp == default ? DateTime.UtcNow : Timestamp;
}