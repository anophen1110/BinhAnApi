using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IAdvanceRequestAttachRepository : IRepository<AdvanceRequestAttach>
    {
        Task<IEnumerable<AdvanceRequestAttach>> GetByParentId(Guid id);
        Task<(IEnumerable<AdvanceRequestAttach>, int)> Filter(string? keyword, IFopRequest request);
        void Update(IEnumerable<AdvanceRequestAttach> t);
        void Add(IEnumerable<AdvanceRequestAttach> t);
        void Remove(IEnumerable<AdvanceRequestAttach> t);
        Task<IEnumerable<AdvanceRequestAttach>> GetById(List<Guid> listId);
    }
}
