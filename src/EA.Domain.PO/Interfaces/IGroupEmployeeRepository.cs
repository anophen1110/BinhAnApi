using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IGroupEmployeeRepository : IRepository<GroupEmployee>
    {
        Task<GroupEmployee> GetByCode(string code);
        Task<(IEnumerable<GroupEmployee>, int)> Filter(string? keyword, int? status, IFopRequest request);
        Task<IEnumerable<GroupEmployee>> GetListCbx(int? status);
        Task<IEnumerable<GroupEmployee>> GetByListId(List<Guid>? listId);
    }
}
