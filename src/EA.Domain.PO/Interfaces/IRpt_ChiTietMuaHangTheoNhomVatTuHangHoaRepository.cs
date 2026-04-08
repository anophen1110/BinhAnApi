using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRpt_ChiTietMuaHangTheoNhomVatTuHangHoaRepository : IRepository<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa>
    {
        Task<(IEnumerable<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa>> GetByParentId(Guid id);
        void Add(IEnumerable<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa> t);
        void Update(IEnumerable<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa> t);
        void Remove(IEnumerable<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa> t);
    }
}
