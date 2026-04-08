using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPaymentInfomationRepository : IRepository<PaymentInfomation>
    {
        void Add(IEnumerable<PaymentInfomation> t);
        void Update(IEnumerable<PaymentInfomation> t);
        void Remove(IEnumerable<PaymentInfomation> t);
        Task<IEnumerable<PaymentInfomation>> GetByParentId(Guid id);
        Task<IEnumerable<PaymentInfomation>> GetByRecordId(Guid id);
        Task<IEnumerable<PaymentInfomation>> GetListById(Guid id);
        Task<IEnumerable<PaymentInfomation>> GetByListRecordId(List<Guid> listId);
        Task<(IEnumerable<PaymentInfomation>, int)> Filter(string? keyword, IFopRequest request);
        Task<AmountPaymentInfomation> GetAmount(string type);
    }
}
