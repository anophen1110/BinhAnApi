using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IPaymentMethodRepository : IRepository<PaymentMethod>
    {
        Task<Boolean> CheckExist(string? code, Guid? id);
        Task<IEnumerable<PaymentMethod>> Filter(string? keyword, Dictionary<string, object> filter, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, Dictionary<string, object> filter);
        Task<IEnumerable<PaymentMethod>> GetListListBox(Guid? organizationId, int? status, string? keyword);
        Task<bool> IsNotBeingUsed(Guid id);
        void Update(IEnumerable<PaymentMethod> t);
        Task<IEnumerable<PaymentMethod>> GetById(List<Guid> listId);
    }
}
