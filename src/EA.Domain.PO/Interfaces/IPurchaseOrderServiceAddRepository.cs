using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IPurchaseOrderServiceAddRepository : IRepository<PurchaseOrderServiceAdd>
    {
        void Update(IEnumerable<PurchaseOrderServiceAdd> t);
        void Add(IEnumerable<PurchaseOrderServiceAdd> t);
        void Remove(IEnumerable<PurchaseOrderServiceAdd> t);
        Task<IEnumerable<PurchaseOrderServiceAdd>> GetByParentId(Guid id);
    }
}
