using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IOrganizationInfoRepository : IRepository<OrganizationInfo>
    {
        Task<OrganizationInfo> GetByCode(string code);
        Task<IEnumerable<OrganizationInfo>> Filter(string? keyword, int? status, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, int? status);
        Task<IEnumerable<OrganizationInfo>> GetListCbx(int? status);
        Task<IEnumerable<OrganizationInfo>> GetByVendorId(Guid vendorId);
    }
}
