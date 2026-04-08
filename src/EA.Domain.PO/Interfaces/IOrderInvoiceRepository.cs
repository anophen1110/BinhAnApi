using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IOrderInvoiceRepository : IRepository<OrderInvoice>
    {
        void Add(IEnumerable<OrderInvoice> t);
        void Update(IEnumerable<OrderInvoice> t);
        void Remove(IEnumerable<OrderInvoice> t);
        Task<IEnumerable<OrderInvoice>> GetByParentId(Guid id);
    }
}
