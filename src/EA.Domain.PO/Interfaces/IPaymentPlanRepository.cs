using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IPaymentPlanRepository : IRepository<PaymentPlan>
    {
        void Add(IEnumerable<PaymentPlan> t);
        void Update(IEnumerable<PaymentPlan> t);
        void Remove(IEnumerable<PaymentPlan> t);
        Task<IEnumerable<PaymentPlan>> GetByParentId(Guid id);
    }
}
