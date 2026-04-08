using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPurchaseContractRepository : IRepository<PurchaseContract>
    {
        Task<PurchaseContract> GetByCode(string code);
        Task<IEnumerable<PurchaseContract>> GetByOrderId(Guid id);
        Task<IEnumerable<PurchaseContract>> GetListCbx(int? status);
        Task<IEnumerable<PurchaseContract>> GetByVendor(string code);
        Task<(IEnumerable<PurchaseContractPaging>, int)> Filter(string? keyword, Guid? accountId, IFopRequest request);
        Task<IEnumerable<PurchaseContract>> Filter(Dictionary<string, object> filter, string getReference);
    }
}
