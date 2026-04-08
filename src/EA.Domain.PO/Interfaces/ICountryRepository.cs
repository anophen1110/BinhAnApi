using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface ICountryRepository : IRepository<Country>
    {
        Task<Country> GetByCode(string? key);
        Task<IEnumerable<Country>> Filter(string? keyword, int? status, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, int? status);
        Task<IEnumerable<Country>> GetAllHaveActive();
    }
}
