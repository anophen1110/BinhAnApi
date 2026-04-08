using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IObjectWorkProcessRepository : IRepository<ObjectWorkProcess>
    {
        void Add(IEnumerable<ObjectWorkProcess> t);
        void Update(IEnumerable<ObjectWorkProcess> t);
        void Remove(IEnumerable<ObjectWorkProcess> t);
        Task<IEnumerable<ObjectWorkProcess>> GetByParentId(Guid id);
    }
}
