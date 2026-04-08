using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPaymentTermRepository : IRepository<PaymentTerm>
    {
        Task<PaymentTerm> GetByCode(string code);
        Task<Boolean> CheckExist(string? code, Guid? id);
        Task<IEnumerable<PaymentTerm>> Filter(string? keyword, int? status, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, int? status); 
        Task<IEnumerable<PaymentTerm>> GetListListBox(int? status, string? keyword, Guid? organizationId);
        Task<bool> IsNotBeingUsed(Guid id);

        void Update(IEnumerable<PaymentTerm> t);
    }
}
