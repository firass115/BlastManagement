using BlastManagement.Application.ReadModels;
using BlastManagement.Domain.Abstractions;

namespace BlastManagement.Application.Contracts
{
    public interface IBlastProjection
    {
        void Apply(IDomainEvent domainEvent);

        BlastReadModel? Get(Guid blastId);
    }
}
