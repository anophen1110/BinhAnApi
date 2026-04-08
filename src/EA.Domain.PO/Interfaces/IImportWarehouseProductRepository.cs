using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IImportWarehouseProductRepository : IRepository<ImportWarehouseProduct>
    {
        Task<IEnumerable<ImportWarehouseProduct>> GetByParentId(Guid id);
        Task<IEnumerable<ImportWarehouseProduct>> GetByParentId(Guid id, string reference);
        Task<IEnumerable<ImportWarehouseProduct>> GetByListParentId(List<Guid>? id);
        Task<IEnumerable<ImportWarehouseProduct>> GetByListPurchaseProductId(List<Guid>? listId);
        Task<(IEnumerable<ImportWarehouseProduct>, int)> Filter(string? keyword, IFopRequest request);
        void Update(IEnumerable<ImportWarehouseProduct> items);
        void Add(IEnumerable<ImportWarehouseProduct> items);
        void Remove(IEnumerable<ImportWarehouseProduct> t);
    }
}
