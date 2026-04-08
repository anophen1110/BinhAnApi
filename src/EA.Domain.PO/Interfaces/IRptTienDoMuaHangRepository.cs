using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptTienDoMuaHangRepository : IRepository<RptTienDoMuaHang>
    {
        Task<(IEnumerable<RptTienDoMuaHang>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptTienDoMuaHang>> GetByParentId(Guid id);
        void Add(IEnumerable<RptTienDoMuaHang> t);
        void Update(IEnumerable<RptTienDoMuaHang> t);
        void Remove(IEnumerable<RptTienDoMuaHang> t);
    }   
}
