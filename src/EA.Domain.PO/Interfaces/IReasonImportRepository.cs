using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IReasonImportRepository : IRepository<ReasonImport>
    {
        Task<(IEnumerable<ReasonImport>, int)> Filter(string? keyword, IFopRequest request);

        Task<IEnumerable<ReasonImport>> GetListCbx(int? status);
    }
}
