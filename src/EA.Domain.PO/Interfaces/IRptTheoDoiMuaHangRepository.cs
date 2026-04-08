using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptTheoDoiMuaHangRepository : IRepository<RptTheoDoiMuaHang>
    {
        Task<(IEnumerable<RptTheoDoiMuaHang>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptTheoDoiMuaHang>> GetByParentId(Guid id);
        void Add(IEnumerable<RptTheoDoiMuaHang> t);
        void Update(IEnumerable<RptTheoDoiMuaHang> t);
        void Remove(IEnumerable<RptTheoDoiMuaHang> t);
    }   
}
