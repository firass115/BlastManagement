using BlastManagement.Application.Contracts;
using BlastManagement.Application.ReadModels;

namespace BlastManagement.Application.Queries.GetBlast
{
    public class GetBlastHandler(IBlastProjection blastProjection)
    {
        public BlastReadModel Handle(GetBlastQuery query)
        {
            var blast = blastProjection.Get(query.BlastId);

            if (blast is null)
                throw new KeyNotFoundException($"Blast '{query.BlastId}' was not found.");

            return blast;
        }
    }
}
