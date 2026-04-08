using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptTinhHinhThucHienDMHRepository : IRepository<RptTinhHinhThucHienDMH>
    {
        Task<(IEnumerable<RptTinhHinhThucHienDMH>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptTinhHinhThucHienDMH>> GetByParentId(Guid id);
        void Add(IEnumerable<RptTinhHinhThucHienDMH> t);
        void Update(IEnumerable<RptTinhHinhThucHienDMH> t);
        void Remove(IEnumerable<RptTinhHinhThucHienDMH> t);
    }   
}
