using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRpt_TheoLinhVucRepository : IRepository<Rpt_TheoLinhVuc>
    {
        Task<(IEnumerable<Rpt_TheoLinhVuc>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<Rpt_TheoLinhVuc>> GetByParentId(Guid id);
        void Add(IEnumerable<Rpt_TheoLinhVuc> t);
        void Update(IEnumerable<Rpt_TheoLinhVuc> t);
        void Remove(IEnumerable<Rpt_TheoLinhVuc> t);
    }
}
