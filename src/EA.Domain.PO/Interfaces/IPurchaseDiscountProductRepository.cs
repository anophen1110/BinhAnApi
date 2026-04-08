using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPurchaseDiscountProductRepository : IRepository<PurchaseDiscountProduct>
    {
        void Add(IEnumerable<PurchaseDiscountProduct> t);
        void Update(IEnumerable<PurchaseDiscountProduct> t);
        void Remove(IEnumerable<PurchaseDiscountProduct> t);
        Task<(IEnumerable<PurchaseDiscountProduct>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<PurchaseDiscountProduct>> GetByParentId(Guid id);
        Task<IEnumerable<PurchaseDiscountProduct>> GetByListParentId(List<Guid> listId);
    }
}
