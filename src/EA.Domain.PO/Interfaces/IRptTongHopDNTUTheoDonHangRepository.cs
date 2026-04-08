using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptTongHopDNTUTheoDonHangRepository : IRepository<RptTongHopDNTUTheoDonHang>
    {
        Task<(IEnumerable<RptTongHopDNTUTheoDonHang>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptTongHopDNTUTheoDonHang>> GetByParentId(Guid id);
        void Add(IEnumerable<RptTongHopDNTUTheoDonHang> t);
        void Update(IEnumerable<RptTongHopDNTUTheoDonHang> t);
        void Remove(IEnumerable<RptTongHopDNTUTheoDonHang> t);
    }   
}
