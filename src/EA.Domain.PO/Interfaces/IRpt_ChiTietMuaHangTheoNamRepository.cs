using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRpt_ChiTietMuaHangTheoNamRepository : IRepository<Rpt_ChiTietMuaHangTheoNam>
    {
        Task<(IEnumerable<Rpt_ChiTietMuaHangTheoNam>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<Rpt_ChiTietMuaHangTheoNam>> GetByParentId(Guid id);
        void Add(IEnumerable<Rpt_ChiTietMuaHangTheoNam> t);
        void Update(IEnumerable<Rpt_ChiTietMuaHangTheoNam> t);
        void Remove(IEnumerable<Rpt_ChiTietMuaHangTheoNam> t);
    }
}
