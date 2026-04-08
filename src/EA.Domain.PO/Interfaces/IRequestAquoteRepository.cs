using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IRequestAquoteRepository : IRepository<RequestAquote>
    {
        Task<RequestAquote> GetByCode(string code);
        Task<(IEnumerable<RequestAquote>, int)> Filter(string? keyword, IFopRequest request);
    }
}
