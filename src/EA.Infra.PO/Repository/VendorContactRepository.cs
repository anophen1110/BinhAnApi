using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class VendorContactRepository : IVendorContactRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<VendorContact> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public VendorContactRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<VendorContact>();
        }

        public void Add(VendorContact item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<VendorContact> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<VendorContact>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<VendorContact> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(VendorContact item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<VendorContact> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(VendorContact item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<VendorContact> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<VendorContact>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.VendorId == id || x.EmployeeId == id).OrderBy(x=>x.DisplayOrder).ToListAsync();
        }
    }
}
