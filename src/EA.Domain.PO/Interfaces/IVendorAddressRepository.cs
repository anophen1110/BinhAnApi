using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IVendorAddressRepository : IRepository<VendorAddress>
    {
        void Add(IEnumerable<VendorAddress> t);
        void Update(IEnumerable<VendorAddress> t);
        void Remove(IEnumerable<VendorAddress> t);
        Task<IEnumerable<VendorAddress>> GetByParentId(Guid id);
    }
}
