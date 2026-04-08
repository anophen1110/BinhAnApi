using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IVendorContactRepository : IRepository<VendorContact>
    {
        void Add(IEnumerable<VendorContact> t);
        void Update(IEnumerable<VendorContact> t);
        void Remove(IEnumerable<VendorContact> t);
        Task<IEnumerable<VendorContact>> GetByParentId(Guid id);
    }
}
