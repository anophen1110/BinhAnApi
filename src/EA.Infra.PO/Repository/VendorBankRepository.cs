using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class VendorBankRepository : IVendorBankRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<VendorBank> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public VendorBankRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<VendorBank>();
        }

        public void Add(VendorBank item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<VendorBank> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<VendorBank>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<VendorBank> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(VendorBank item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<VendorBank> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(VendorBank item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<VendorBank> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<VendorBank>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.VendorId == id || x.EmployeeId == id).OrderBy(x=>x.SortOrder).ToListAsync();
        }
    }
}
