using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        Task<(IEnumerable<Employee>, int)> Filter(string? keyword, Dictionary<string, object> filter, IFopRequest request);
        Task<IEnumerable<Employee>> GetListCbx(int? status, Guid? groupId);
        Task<Employee> GetByIdQuery(Guid id);
        Task<Employee> GetByAccountId(Guid? accountId);
        Task<Employee> GetByCode(string code);
        Task<bool> IsNotBeingUsed(Guid id);
    }
}
