using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IPurchaseRequestMappingOrderRepository : IRepository<PurchaseRequestMappingOrder>
    {
        void Update(IEnumerable<PurchaseRequestMappingOrder> t);
        void Add(IEnumerable<PurchaseRequestMappingOrder> t);
        void Remove(IEnumerable<PurchaseRequestMappingOrder> t);
        Task<IEnumerable<PurchaseRequestMappingOrder>> GetByPurchaseOrder(Guid id);
        Task<IEnumerable<PurchaseRequestMappingOrder>> GetByPurchaseProductId(List<Guid>? listId);
        Task<IEnumerable<PurchaseRequestMappingOrder>> GetByPurchaseRequestId(List<Guid>? listId);
        Task<IEnumerable<PurchaseRequestMappingOrder>> GetByListPurchaseOrderId(string id);
    }
}
