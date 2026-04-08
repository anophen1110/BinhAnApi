using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptSoChiTietMuaHangRepository : IRepository<RptSoChiTietMuaHang>
    {
        Task<(IEnumerable<RptSoChiTietMuaHangPaging>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptSoChiTietMuaHang>> GetByParentId(Guid id);
        void Add(IEnumerable<RptSoChiTietMuaHang> t);
        void Update(IEnumerable<RptSoChiTietMuaHang> t);
        void Remove(IEnumerable<RptSoChiTietMuaHang> t);
    }
}
