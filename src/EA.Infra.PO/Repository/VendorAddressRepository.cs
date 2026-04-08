using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class VendorAddressRepository : IVendorAddressRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<VendorAddress> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public VendorAddressRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<VendorAddress>();
        }

        public void Add(VendorAddress item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<VendorAddress>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<VendorAddress> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(VendorAddress item)
        {
            DbSet.Remove(item);
        }

        public void Update(VendorAddress item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<VendorAddress> t)
        {
            DbSet.UpdateRange(t);
        }
        public void Remove(IEnumerable<VendorAddress> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Add(IEnumerable<VendorAddress> t)
        {
            DbSet.AddRange(t);
        }
        public async Task<IEnumerable<VendorAddress>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.VendorId == id || x.EmployeeId == id).OrderBy(x => x.DisplayOrder).ToListAsync();
        }
    }
}
