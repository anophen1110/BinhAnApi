using EA.Domain.PO.Models;
using EA.NetDevPack.Data;

namespace EA.Domain.PO.Interfaces
{
    public interface IVendorBankRepository : IRepository<VendorBank>
    {
        void Add(IEnumerable<VendorBank> t);
        void Update(IEnumerable<VendorBank> t);
        void Remove(IEnumerable<VendorBank> t);
        Task<IEnumerable<VendorBank>> GetByParentId(Guid id);
    }
}
