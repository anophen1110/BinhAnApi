using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Domain.PO.Interfaces
{
    public interface IWardRepository : IRepository<Ward>
    {
        Task<Ward> GetByCode(string? key);
        Task<IEnumerable<Ward>> GetByDistrictId(string? districtId);
        Task<IEnumerable<Ward>> Filter(string? keyword, int? status, string? districtId, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, int? status, string? districtId);
        Task<IEnumerable<Ward>> GetAllHaveActive();
    }
}
