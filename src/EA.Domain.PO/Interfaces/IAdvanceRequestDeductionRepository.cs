using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IAdvanceRequestDeductionRepository : IRepository<AdvanceRequestDeduction>
    {
        Task<IEnumerable<AdvanceRequestDeduction>> GetByParentId(Guid id);
        Task<(IEnumerable<AdvanceRequestDeduction>, int)> Filter(string? keyword, IFopRequest request);
        void Update(IEnumerable<AdvanceRequestDeduction> t);
        void Add(IEnumerable<AdvanceRequestDeduction> t);
        void Remove(IEnumerable<AdvanceRequestDeduction> t);
        Task<IEnumerable<AdvanceRequestDeduction>> GetById(List<Guid> listId);
    }
}
