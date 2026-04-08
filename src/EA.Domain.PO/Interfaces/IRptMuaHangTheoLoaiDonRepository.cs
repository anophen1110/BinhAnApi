using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptMuaHangTheoLoaiDonRepository : IRepository<RptMuaHangTheoLoaiDon>
    {
        Task<(IEnumerable<RptMuaHangTheoLoaiDonPaging>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptMuaHangTheoLoaiDon>> GetByParentId(Guid id);
        void Add(IEnumerable<RptMuaHangTheoLoaiDon> t);
        void Update(IEnumerable<RptMuaHangTheoLoaiDon> t);
        void Remove(IEnumerable<RptMuaHangTheoLoaiDon> t);
    }   
}
