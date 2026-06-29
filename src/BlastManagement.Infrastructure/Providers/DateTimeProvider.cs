using BlastManagement.Application.Contracts;

namespace BlastManagement.Infrastructure.Providers
{
    public sealed class DateTimeProvider : IDateTimeProvider
    {
        public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    }
}
