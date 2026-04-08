using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IObjectAddressRepository : IRepository<ObjectAddress>
    {
        void Add(IEnumerable<ObjectAddress> t);
        void Update(IEnumerable<ObjectAddress> t);
        void Remove(IEnumerable<ObjectAddress> t);
        Task<IEnumerable<ObjectAddress>> GetByParentId(Guid id);
        Task<IEnumerable<ObjectAddress>?> GetByObjectId(Guid objectId);
    }
}
