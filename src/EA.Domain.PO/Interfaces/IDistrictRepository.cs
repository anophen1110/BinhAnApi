using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IDistrictRepository : IRepository<District>
    {
        Task<District> GetByCode(string? key);
        Task<IEnumerable<District>> GetByStateProvinceId(string? stateProvinceId);
        Task<IEnumerable<District>> Filter(string? keyword, int? status, string? stateProvinceId, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, int? status, string? stateProvinceId);
        Task<IEnumerable<District>> GetAllHaveActive();
    }
}
