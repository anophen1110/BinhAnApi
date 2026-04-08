using EA.Domain.PO.Models;
using EA.NetDevPack.Data;
using EA.NetDevPack.Queries;

namespace EA.Domain.PO.Interfaces
{
    public interface IPriceListRepository : IRepository<PriceList>
    {
        Task<PriceList> GetByCode(string code);
        Task<(IEnumerable<PriceList>, int)> Filter(string? keyword, DateTime? date, IFopRequest request, bool? getDetail);
        Task<IEnumerable<PriceList>> GetListCbx(int? status, Guid? objectId);
        Task<bool> IsNotBeingUsed(Guid id);
        Task<IEnumerable<PriceList>> GetByVendor(string code);
    }
}
