using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface ICriteriaGroupRepository : IRepository<CriteriaGroup>
    {
        Task<Boolean> CheckExist(string? code, Guid? id);
        Task<(IEnumerable<CriteriaGroup>, int)> Filter(string keyword, IFopRequest request);
        Task<IEnumerable<CriteriaGroup>> Filter(IEnumerable<Guid> ids);
        void Add(IEnumerable<CriteriaGroup> t);
        void Update(IEnumerable<CriteriaGroup> t);
        void Remove(IEnumerable<CriteriaGroup> t);
        void UpdateField(IEnumerable<CriteriaGroup> t);
        Task<IEnumerable<CriteriaGroup>> Filter(string keyword, Dictionary<string, object> filter);
        Task<IEnumerable<CriteriaGroup>> Filter(Guid? id);
    }
}
