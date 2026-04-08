using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPurchaseOrderRepository : IRepository<PurchaseOrder>
    {
        Task<PurchaseOrder> GetByCode(string code);
        Task<IEnumerable<PurchaseOrder>> GetListCbx(int? status);
        Task<IEnumerable<PurchaseOrder>> GetByContract(Guid id);
        Task<IEnumerable<PurchaseOrder>> GetByContract(List<Guid> id, string? includesList);
        Task<IEnumerable<PurchaseOrder>> GetById(List<Guid> listId, List<string> listReference);
        Task<IEnumerable<PurchaseOrder>> GetListById(Guid id);
        Task<IEnumerable<PurchaseOrder>> GetListById(string listId);
        Task<IEnumerable<PurchaseOrder>> GetByVendor(string code);
        Task<IEnumerable<PurchaseOrder>> GetByVendor(IEnumerable<string> code);
        Task<(IEnumerable<PurchaseOrder>, int)> Filter(string? keyword, Guid? accountId, IFopRequest request);
        Task<IEnumerable<PurchaseOrder>> Filter(Dictionary<string, object> filter, string getReference);
        void Update(IEnumerable<PurchaseOrder> t);
    }
}
