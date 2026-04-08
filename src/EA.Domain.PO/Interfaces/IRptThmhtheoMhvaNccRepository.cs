using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRptThmhtheoMhvaNccRepository : IRepository<RptThmhtheoMhvaNcc>
    {
        Task<(IEnumerable<RptThmhtheoMhvaNcc>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RptThmhtheoMhvaNcc>> GetByParentId(Guid id);
        void Add(IEnumerable<RptThmhtheoMhvaNcc> t);
        void Update(IEnumerable<RptThmhtheoMhvaNcc> t);
        void Remove(IEnumerable<RptThmhtheoMhvaNcc> t);
    }   
}
