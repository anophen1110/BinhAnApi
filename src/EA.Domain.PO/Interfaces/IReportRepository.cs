using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IReportRepository : IRepository<Report>
    {
        Task<(IEnumerable<Report>, int)> Filter(string? keyword, IFopRequest request);
    }
}
