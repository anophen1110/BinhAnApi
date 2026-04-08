using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IPriceListDetailRepository : IRepository<PriceListDetail>
    {
        Task<IEnumerable<PriceListDetail>> GetByPriceListId(Guid id);
        Task<IEnumerable<PriceListDetail>> GetByItemId(Guid id);
        void Add(IEnumerable<PriceListDetail> t);
        void Update(IEnumerable<PriceListDetail> t);
        void Remove(IEnumerable<PriceListDetail> t);
    }
}
