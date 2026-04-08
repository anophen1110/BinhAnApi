using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IGroupVendorRepository : IRepository<GroupVendor>
    {
        Task<GroupVendor> GetByCode(string code);
        Task<IEnumerable<GroupVendor>> Filter(string? keyword, int? status, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, int? status);
        Task<IEnumerable<GroupVendor>> GetListCbx(int? status);
        bool CheckUsing(Guid id);
    }
}
