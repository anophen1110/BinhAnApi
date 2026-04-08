using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IOrderPaidRepository : IRepository<OrderPaid>
    {
        void Add(IEnumerable<OrderPaid> t);
        void Update(IEnumerable<OrderPaid> t);
        void Remove(IEnumerable<OrderPaid> t);
        Task<IEnumerable<OrderPaid>> GetByParentId(Guid id);
    }
}
