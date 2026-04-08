using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IImportWarehouseReceiptProductRepository : IRepository<ImportWarehouseReceiptProduct>
    {
        void Add(IEnumerable<ImportWarehouseReceiptProduct> t);
        void Update(IEnumerable<ImportWarehouseReceiptProduct> t);
        void Remove(IEnumerable<ImportWarehouseReceiptProduct> t);
        Task<IEnumerable<ImportWarehouseReceiptProduct>> GetByParentId(Guid id);
    }
}
