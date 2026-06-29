namespace BlastManagement.Application.DTOs
{
    public sealed record DomainEventDto(
      string EventType,
      Guid AggregateId,
      DateTimeOffset OccurredOn,
      object Data
  );
}
