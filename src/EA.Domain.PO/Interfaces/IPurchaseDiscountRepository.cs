using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPurchaseDiscountRepository : IRepository<PurchaseDiscount>
    {
        Task<PurchaseDiscount> GetByCode(string code);
        Task<IEnumerable<PurchaseDiscount>> GetByOrder(Guid id);
        Task<IEnumerable<PurchaseDiscount>> GetByOrder(string ordercode, bool? getDetail);
        Task<IEnumerable<PurchaseDiscount>> GetByOrder(List<string> ordercode, bool? getDetail);
        Task<(IEnumerable<PurchaseDiscount>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<PurchaseDiscountProductPlus>> Filter(Dictionary<string, object> filter);
    }
}
