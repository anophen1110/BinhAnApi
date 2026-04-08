using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IContractTypeRepository : IRepository<ContractType>
    {
        Task<ContractType> GetByCode(string code);
        Task<IEnumerable<ContractType>> Filter(string? keyword, int? status, int pagesize, int pageindex);
        Task<int> FilterCount(string? keyword, int? status);
        Task<bool> IsNotBeingUsed(Guid id);
        Task<IEnumerable<ContractType>> GetListCbx(int? status);
    }
}
