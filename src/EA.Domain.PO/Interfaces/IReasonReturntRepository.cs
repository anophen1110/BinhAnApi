using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IReasonReturnRepository : IRepository<ReasonReturn>
    {
        Task<(IEnumerable<ReasonReturn>, int)> Filter(string? keyword, IFopRequest request);

        Task<IEnumerable<ReasonReturn>> GetListCbx(int? status);
    }
}
