using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptThmutheoMhvaNvRepository : IRepository<RptThmutheoMhvaNv>
    {
        Task<(IEnumerable<RptThmutheoMhvaNv>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptThmutheoMhvaNv>> GetByParentId(Guid id);
        void Add(IEnumerable<RptThmutheoMhvaNv> t);
        void Update(IEnumerable<RptThmutheoMhvaNv> t);
        void Remove(IEnumerable<RptThmutheoMhvaNv> t);
    }   
}
