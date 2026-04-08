using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRpt_NhaCungCapTheoNhomVatTuRepository : IRepository<Rpt_NhaCungCapTheoNhomVatTu>
    {
        Task<(IEnumerable<Rpt_NhaCungCapTheoNhomVatTu>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<Rpt_NhaCungCapTheoNhomVatTu>> GetByParentId(Guid id);
        void Add(IEnumerable<Rpt_NhaCungCapTheoNhomVatTu> t);
        void Update(IEnumerable<Rpt_NhaCungCapTheoNhomVatTu> t);
        void Remove(IEnumerable<Rpt_NhaCungCapTheoNhomVatTu> t);
    }
}
