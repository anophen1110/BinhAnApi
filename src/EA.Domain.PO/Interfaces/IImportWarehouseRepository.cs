using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IImportWarehouseRepository : IRepository<ImportWarehouse>
    {
        Task<ImportWarehouse> GetByCode(string code);
        Task<IEnumerable<ImportWarehouse>> GetListCbx(int? status);
        Task<IEnumerable<ImportWarehouse>> GetByOrderCode(string orderCode);
        Task<(IEnumerable<ImportWarehouse>, int)> Filter(string? keyword, Guid? accountId, IFopRequest request);
        Task<IEnumerable<ImportWarehouse>> GetByVendor(string code);
    }
}
