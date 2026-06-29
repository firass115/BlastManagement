using BlastManagement.Application.Contracts;

namespace BlastManagement.Infrastructure.Providers
{
    public sealed class GuidProvider : IGuidProvider
    {
        public Guid NewGuid() => Guid.NewGuid();
    }
}
