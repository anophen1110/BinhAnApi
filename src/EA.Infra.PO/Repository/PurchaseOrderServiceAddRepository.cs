using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class PurchaseOrderServiceAddRepository : IPurchaseOrderServiceAddRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseOrderServiceAdd> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseOrderServiceAddRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PurchaseOrderServiceAdd>();
        }

        public void Add(PurchaseOrderServiceAdd item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<PurchaseOrderServiceAdd> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PurchaseOrderServiceAdd>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PurchaseOrderServiceAdd> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }
        public async Task<IEnumerable<PurchaseOrderServiceAdd>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.PurchaseOrderId == id).ToListAsync();
        }

        public void Remove(PurchaseOrderServiceAdd item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<PurchaseOrderServiceAdd> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(PurchaseOrderServiceAdd item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<PurchaseOrderServiceAdd> t)
        {
            DbSet.UpdateRange(t);
        }
    }
}
