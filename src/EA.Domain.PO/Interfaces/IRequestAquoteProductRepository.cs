using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRequestAquoteProductRepository : IRepository<RequestAquoteProduct>
    {
        void Add(IEnumerable<RequestAquoteProduct> t);
        void Update(IEnumerable<RequestAquoteProduct> t);
        void Remove(IEnumerable<RequestAquoteProduct> t);
        Task<(IEnumerable<RequestAquoteProduct>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<RequestAquoteProduct>> GetByParentId(Guid id);
        Task<IEnumerable<RequestAquoteProduct>> GetByListParentId(List<Guid> listId);
    }
}
