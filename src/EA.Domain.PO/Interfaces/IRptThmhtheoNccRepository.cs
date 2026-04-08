using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptThmhtheoNccRepository : IRepository<RptThmhtheoNcc>
    {
        Task<(IEnumerable<RptThmhtheoNcc>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptThmhtheoNcc>> GetByParentId(Guid id);
        void Add(IEnumerable<RptThmhtheoNcc> t);
        void Update(IEnumerable<RptThmhtheoNcc> t);
        void Remove(IEnumerable<RptThmhtheoNcc> t);
    }   
}
