using EA.Domain.PO.Models;
using EA.Domain.WMS.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.WMS.Interfaces
{
    public interface IProductItemListRepository : IRepository<ProductItemList>
    {
        void Add(IEnumerable<ProductItemList> t);
        void Update(IEnumerable<ProductItemList> t);
        void Remove(IEnumerable<ProductItemList> t);
        Task<IEnumerable<ProductItemList>> GetByParentId(Guid id);
    }
}
