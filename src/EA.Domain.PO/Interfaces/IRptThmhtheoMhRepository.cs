using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptThmhtheoMhRepository : IRepository<RptThmhtheoMh>
    {
        Task<(IEnumerable<RptThmhtheoMh>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptThmhtheoMh>> GetByParentId(Guid id);
        void Add(IEnumerable<RptThmhtheoMh> t);
        void Update(IEnumerable<RptThmhtheoMh> t);
        void Remove(IEnumerable<RptThmhtheoMh> t);
    }   
}
