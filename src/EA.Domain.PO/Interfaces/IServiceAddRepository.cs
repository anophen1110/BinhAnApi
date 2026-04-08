using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IServiceAddRepository : IRepository<ServiceAdd>
    {
        Task<Boolean> CheckExist(string? code, Guid? id);
        Task<IEnumerable<ServiceAdd>> Filter(string? keyword, int? status, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, int? status);
        Task<IEnumerable<ServiceAdd>> GetListListBox(string? keyword, int? status);
        void Update(IEnumerable<ServiceAdd> serviceAdds);
    }
}
