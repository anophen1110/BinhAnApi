using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPaymentRequestDetailRepository : IRepository<PaymentRequestDetail>
    {
        Task<IEnumerable<PaymentRequestDetail>> GetByParentId(Guid id);
        Task<IEnumerable<PaymentRequestDetail>> GetByOrderId(List<Guid>? listid);
        Task<(IEnumerable<PaymentRequestDetail>, int)> Filter(string? keyword, IFopRequest request);
        void Update(IEnumerable<PaymentRequestDetail> t);
        void Add(IEnumerable<PaymentRequestDetail> t);
        void Remove(IEnumerable<PaymentRequestDetail> t);
    }
}
