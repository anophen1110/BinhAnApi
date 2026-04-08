using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface ITargetSetupRepository : IRepository<TargetSetup>
    {
        Task<Boolean> CheckExist(string? code, Guid? id);
        Task<Boolean> CheckUsedYet(Guid id);
        Task<(IEnumerable<TargetSetup>, int)> Filter(string keyword, IFopRequest request);
        Task<IEnumerable<TargetSetup>> Filter(IEnumerable<Guid> ids);
        void Add(IEnumerable<TargetSetup> t);
        void Update(IEnumerable<TargetSetup> t);
        void Remove(IEnumerable<TargetSetup> t);
        void UpdateField(IEnumerable<TargetSetup> t);
        Task<IEnumerable<TargetSetup>> Filter(string keyword, Dictionary<string, object> filter);
        Task<IEnumerable<TargetSetup>> Filter(Guid? id);
    }
}
