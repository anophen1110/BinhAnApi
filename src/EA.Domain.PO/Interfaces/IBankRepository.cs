using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IBankRepository : IRepository<Bank>
    {
        Task<Boolean> CheckExist(string? code, Guid? id);
        Task<(IEnumerable<Bank>, int)> Filter(string keyword, IFopRequest request);
        Task<IEnumerable<Bank>> Filter(string keyword, Dictionary<string, object> filter);
    }
}
