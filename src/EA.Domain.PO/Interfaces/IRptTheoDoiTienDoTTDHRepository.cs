using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptTheoDoiTienDoTTDHRepository : IRepository<RptTheoDoiTienDoTTDH>
    {
        Task<(IEnumerable<RptTheoDoiTienDoTTDH>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptTheoDoiTienDoTTDH>> GetByParentId(Guid id);
        void Add(IEnumerable<RptTheoDoiTienDoTTDH> t);
        void Update(IEnumerable<RptTheoDoiTienDoTTDH> t);
        void Remove(IEnumerable<RptTheoDoiTienDoTTDH> t);
    }   
}
