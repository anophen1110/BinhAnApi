using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface ICatalogRepository : IRepository<Catalog>
    {
        Task<(IEnumerable<Catalog>, int)> Filter(string? keyword, int? type, int? status, IFopRequest request);
        Task<Catalog> GetByCode(string? code);
        Task<Catalog> GetByCodeAndType(string? code, int? type, Guid? organizationId);
        Task<IEnumerable<Catalog>> GetListCbx(int? status, int? type);
    }
}
