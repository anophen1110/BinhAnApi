using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRpt_ChiTietMuaHangTheoMatHangRepository : IRepository<Rpt_ChiTietMuaHangTheoMatHang>
    {
        Task<(IEnumerable<Rpt_ChiTietMuaHangTheoMatHang>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<Rpt_ChiTietMuaHangTheoMatHang>> GetByParentId(Guid id);
        void Add(IEnumerable<Rpt_ChiTietMuaHangTheoMatHang> t);
        void Update(IEnumerable<Rpt_ChiTietMuaHangTheoMatHang> t);
        void Remove(IEnumerable<Rpt_ChiTietMuaHangTheoMatHang> t);
    }
}
