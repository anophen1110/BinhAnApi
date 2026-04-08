using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRpt_TDTTTTGRepository : IRepository<Rpt_TDTTTTG>
    {
        Task<(IEnumerable<Rpt_TDTTTTG>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<Rpt_TDTTTTG>> GetByParentId(Guid id);
        void Add(IEnumerable<Rpt_TDTTTTG> t);
        void Update(IEnumerable<Rpt_TDTTTTG> t);
        void Remove(IEnumerable<Rpt_TDTTTTG> t);
    }
}
