using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPurchaseRequestDetailRepository : IRepository<PurchaseRequestDetail>
    {
        Task<IEnumerable<PurchaseRequestDetail>> GetByParentId(Guid id);
        Task<PurchaseRequestDetail> GetByPriceListId(Guid id);
        Task<IEnumerable<PurchaseRequestDetail>> GetByParentId(List<Guid> list); 
        Task<IEnumerable<PurchaseRequestDetail>> GetById(List<Guid> list);
        Task<IEnumerable<PurchaseOrder>> GetPurchaseOrderId(Guid id);
        Task<IEnumerable<PurchaseRequestDetail>> GetByVendor(string code);
        Task<(IEnumerable<PurchaseRequestDetailPaging>, int)> Filter(string? keyword, IFopRequest request);
        void Update(IEnumerable<PurchaseRequestDetail> t);
        void Remove(IEnumerable<PurchaseRequestDetail> t);
        void Add(IEnumerable<PurchaseRequestDetail> t);
        Task<IEnumerable<PurchaseRequestDetail>> Filter(Dictionary<string, object> filter);
        Task<(IEnumerable<PurchaseRequestDetail>, int)> FilterDetail(string? keyword, IFopRequest request);
    }
}
