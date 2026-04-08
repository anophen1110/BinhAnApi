using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptTinhHinhThucHienHopDongRepository : IRepository<RptTinhHinhThucHienHopDong>
    {
        Task<(IEnumerable<RptTinhHinhThucHienHopDongPaging>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptTinhHinhThucHienHopDong>> GetByParentId(Guid id);
        void Add(IEnumerable<RptTinhHinhThucHienHopDong> t);
        void Update(IEnumerable<RptTinhHinhThucHienHopDong> t);
        void Remove(IEnumerable<RptTinhHinhThucHienHopDong> t);
    }   
}
