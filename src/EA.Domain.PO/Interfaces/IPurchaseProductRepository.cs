using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPurchaseProductRepository : IRepository<PurchaseProduct>
    {
        void Add(IEnumerable<PurchaseProduct> t);
        void Update(IEnumerable<PurchaseProduct> t);
        void Remove(IEnumerable<PurchaseProduct> t);
        Task<IEnumerable<PurchaseProduct>> GetByParentId(Guid id, string reference);
        Task<IEnumerable<PurchaseProduct>> GetByParentId(Guid id);
        Task<IEnumerable<PurchaseProduct>> GetByParentId(List<Guid> listid);
        Task<IEnumerable<PurchaseProduct>> GetByParentId(List<Guid> listid, string? productId, string? reference);
        Task<IEnumerable<PurchaseOrder>> GetPurchaseOrderByContractDetailId(List<Guid> id);
        Task<IEnumerable<PurchaseProduct>> GetById(List<Guid> listid);
        Task<IEnumerable<PurchaseProduct>> GetById(List<Guid> listid, string? includeList);
        Task<IEnumerable<PurchaseProduct>> GetByItemId(Guid id, int take, int status, Guid? vendorId, string? currencyCode);
        Task<IEnumerable<PurchaseProduct>> GetByListId(List<Guid> listid);
        Task<PurchaseProduct> GetByPriceListId(Guid id);
        Task<(IEnumerable<PurchaseProduct>, int)> ProgressPurchaseFilter(string? keyword, Guid? purchaseTypeId, DateTime? startPurchaseDate, DateTime? endPurchaseDate, DateTime? startExpectedDate, DateTime? endExpectedDate, IFopRequest request);
        Task<IEnumerable<PurchaseProduct>> Filter(Dictionary<string, object> filter);
        Task<(IEnumerable<PurchaseProduct>, int)> Filter(Dictionary<string, object> parameters, IFopRequest request);
        Task<(IEnumerable<PurchaseProductPaging>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<PurchaseProduct>> GetByPurchaseRequestId(Guid id);
        Task<int> CountRecord(List<Guid> guids);
    }
}
