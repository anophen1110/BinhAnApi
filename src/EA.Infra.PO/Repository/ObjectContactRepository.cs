using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class ObjectContactRepository : IObjectContactRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ObjectContact> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ObjectContactRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ObjectContact>();
        }

        public void Add(ObjectContact item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<ObjectContact> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ObjectContact>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ObjectContact> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(ObjectContact item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<ObjectContact> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(ObjectContact item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<ObjectContact> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<ObjectContact>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ObjectId == id).OrderBy(x=>x.SortOrder).ToListAsync();
        }

        public async Task<IEnumerable<ObjectContact>?> GetByObjectId(Guid id)
        {
            return await DbSet.Where(x => x.ObjectId == id).ToListAsync();
        }
    }
}
