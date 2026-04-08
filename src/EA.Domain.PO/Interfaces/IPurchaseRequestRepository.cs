using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPurchaseRequestRepository : IRepository<PurchaseRequest>
    {
        Task<PurchaseRequest> GetByCode(string code);
        Task<PurchaseRequest> GetByIdQuery(Guid id);
        Task<IEnumerable<PurchaseRequest>> GetListCbx(int? status);
        Task<IEnumerable<PurchaseRequest>> GetByIds(List<Guid> ids);
        Task<(IEnumerable<PurchaseRequest>, int)> Filter(string? keyword, bool? isPurchaseDone, Guid? accountId, IFopRequest request);
    }
}
