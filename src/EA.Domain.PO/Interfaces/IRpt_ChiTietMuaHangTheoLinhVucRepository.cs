using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRpt_ChiTietMuaHangTheoLinhVucRepository : IRepository<Rpt_ChiTietMuaHangTheoLinhVuc>
    {
        Task<(IEnumerable<Rpt_ChiTietMuaHangTheoLinhVuc>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<Rpt_ChiTietMuaHangTheoLinhVuc>> GetByParentId(Guid id);
        void Add(IEnumerable<Rpt_ChiTietMuaHangTheoLinhVuc> t);
        void Update(IEnumerable<Rpt_ChiTietMuaHangTheoLinhVuc> t);
        void Remove(IEnumerable<Rpt_ChiTietMuaHangTheoLinhVuc> t);
    }
}
