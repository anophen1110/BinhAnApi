using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class ObjectBankRepository : IObjectBankRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ObjectBank> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ObjectBankRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ObjectBank>();
        }

        public void Add(ObjectBank item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<ObjectBank> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ObjectBank>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ObjectBank> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(ObjectBank item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<ObjectBank> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(ObjectBank item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<ObjectBank> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<ObjectBank>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ObjectId == id).OrderBy(x=>x.SortOrder).ToListAsync();
        }
        public async Task<IEnumerable<ObjectBank>?> GetByObjectId(Guid id)
        {
            return await DbSet.Where(x => x.ObjectId == id).ToListAsync();
        }
    }
}
