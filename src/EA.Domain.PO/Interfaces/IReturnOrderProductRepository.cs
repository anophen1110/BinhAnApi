using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IReturnOrderProductRepository : IRepository<ReturnOrderProduct>
    {
        void Add(IEnumerable<ReturnOrderProduct> t);
        void Update(IEnumerable<ReturnOrderProduct> t);
        void Remove(IEnumerable<ReturnOrderProduct> t);
        Task<(IEnumerable<ReturnOrderProduct>, int)> Filter(string? keyword, IFopRequest request);
        Task<IEnumerable<ReturnOrderProduct>> GetByParentId(Guid id);
        Task<IEnumerable<ReturnOrderProduct>> GetByListParentId(List<Guid> listId);
        Task<IEnumerable<ReturnOrderProduct>> GetByOrderCode(string code);
        Task<IEnumerable<ReturnOrderProduct>> GetByOrderCode(List<string> code);
    }
}
