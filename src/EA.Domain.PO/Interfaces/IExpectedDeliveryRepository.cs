using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IExpectedDeliveryRepository : IRepository<ExpectedDelivery>
    {
        void Update(IEnumerable<ExpectedDelivery> t);
        void Add(IEnumerable<ExpectedDelivery> t);
        void Remove(IEnumerable<ExpectedDelivery> t);
        Task<IEnumerable<ExpectedDelivery>> GetByPurchaseProductId(Guid id);
        Task<IEnumerable<ExpectedDelivery>> GetByPurchaseProductId(List<Guid> listId);
        Task<IEnumerable<ExpectedDelivery>> GetByPurchaseOrderId(Guid id);
        Task<(IEnumerable<ExpectedDelivery>, int)> Filter(IFopRequest request);
    }
}
