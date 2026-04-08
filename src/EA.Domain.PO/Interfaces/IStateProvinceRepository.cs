using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Interfaces
{
    public interface IStateProvinceRepository : IRepository<StateProvince>
    {
        Task<StateProvince> GetByCode(string? key);
        Task<IEnumerable<StateProvince>> GetByCountryId(string? countryId);
        Task<IEnumerable<StateProvince>> Filter(string? keyword, int? status, string? countryId, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, int? status, string? countryId);
        Task<IEnumerable<StateProvince>> GetAllHaveActive();
    }
}
