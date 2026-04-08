using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IReturnOrderRepository : IRepository<ReturnOrder>
    {
        Task<ReturnOrder> GetByCode(string code);
        Task<IEnumerable<ReturnOrder>> GetListCbx(int? status);
        Task<IEnumerable<ReturnOrder>> GetByVendor(string code);
        Task<(IEnumerable<ReturnOrder>, int)> Filter(string? keyword, Guid? accountId, IFopRequest request);
        Task<IEnumerable<ReturnOrderProductPlus>> Filter(Dictionary<string, object> filter);
    }
}
