using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IImportWarehouseReceiptRepository : IRepository<ImportWarehouseReceipt>
    {
        Task<ImportWarehouseReceipt> GetByCode(string code);
        Task<(IEnumerable<ImportWarehouseReceipt>, int)> Filter(Dictionary<string, object> parameters, IFopRequest request);
        Task<IEnumerable<ImportWarehouseReceipt>> GetByParentId(Guid id);
    }
}
