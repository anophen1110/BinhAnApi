using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IObjectContactRepository : IRepository<ObjectContact>
    {
        void Add(IEnumerable<ObjectContact> t);
        void Update(IEnumerable<ObjectContact> t);
        void Remove(IEnumerable<ObjectContact> t);
        Task<IEnumerable<ObjectContact>> GetByParentId(Guid id);
        Task<IEnumerable<ObjectContact>?> GetByObjectId(Guid id);
    }
}
