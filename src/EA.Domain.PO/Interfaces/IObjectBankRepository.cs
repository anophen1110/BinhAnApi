using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IObjectBankRepository : IRepository<ObjectBank>
    {
        void Add(IEnumerable<ObjectBank> t);
        void Update(IEnumerable<ObjectBank> t);
        void Remove(IEnumerable<ObjectBank> t);
        Task<IEnumerable<ObjectBank>> GetByParentId(Guid id);
        Task<IEnumerable<ObjectBank>?> GetByObjectId(Guid id);
    }
}
