using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IPaymentTermDetailRepository : IRepository<PaymentTermDetail>
    {
        Task<IEnumerable<PaymentTermDetail>> GetByParentId(Guid id);
        Task<IEnumerable<PaymentTermDetail>> GetAll(Guid id);
        void Add(IEnumerable<PaymentTermDetail> items);
        void Update(IEnumerable<PaymentTermDetail> items);

        void Remove(IEnumerable<PaymentTermDetail> items);
    }
}
