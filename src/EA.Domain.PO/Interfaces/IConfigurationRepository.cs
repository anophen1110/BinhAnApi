using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IConfigurationRepository : IRepository<Configuration>
    {
        Task<Configuration> GetByCode(string code);
        Task<IEnumerable<Configuration>> Filter(string? keyword, int? status, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, int? status);
        Task<IEnumerable<Configuration>> GetListCbx(int? status);
    }
}
