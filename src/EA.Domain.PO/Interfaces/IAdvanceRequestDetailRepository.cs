using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IAdvanceRequestDetailRepository : IRepository<AdvanceRequestDetail>
    {
        Task<IEnumerable<AdvanceRequestDetail>> GetByParentId(Guid id);
        Task<IEnumerable<AdvanceRequestDetail>> GetByParentId(List<Guid> listId);
        Task<IEnumerable<AdvanceRequestDetail>> GetByOrderId(Guid id);
        Task<IEnumerable<AdvanceRequestDetail>> GetByOrderId(List<Guid>? listId);
        Task<IEnumerable<AdvanceRequestDetail>> GetByListParentId(List<Guid>? listId);
        Task<(IEnumerable<AdvanceRequestDetail>, int)> Filter(string? keyword,int? status, IFopRequest request);
        void Update(IEnumerable<AdvanceRequestDetail> t);
        void Add(IEnumerable<AdvanceRequestDetail> t);
        void Remove(IEnumerable<AdvanceRequestDetail> t);
        Task<IEnumerable<AdvanceRequestDetail>> GetById(List<Guid> listId);
        Task<IEnumerable<AdvanceRequestDetail>> GetByListId(List<Guid> listId);

    }
}
