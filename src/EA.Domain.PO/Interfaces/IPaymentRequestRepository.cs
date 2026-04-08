using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPaymentRequestRepository : IRepository<PaymentRequest>
    {
        Task<PaymentRequest> GetByCode(string code);
        Task<IEnumerable<PaymentRequest>> GetListCbx(int? status);
        Task<IEnumerable<PaymentRequest>> GetByOrderId(Guid id);
        Task<(IEnumerable<PaymentRequest>, int)> Filter(string? keyword, int? paymentStatus, Guid? vendorId, Guid? accountId, IFopRequest request);
    }
}
