using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class ObjectAddressRepository : IObjectAddressRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ObjectAddress> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ObjectAddressRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ObjectAddress>();
        }

        public void Add(ObjectAddress item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ObjectAddress>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ObjectAddress> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(ObjectAddress item)
        {
            DbSet.Remove(item);
        }

        public void Update(ObjectAddress item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<ObjectAddress> t)
        {
            DbSet.UpdateRange(t);
        }
        public void Remove(IEnumerable<ObjectAddress> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Add(IEnumerable<ObjectAddress> t)
        {
            DbSet.AddRange(t);
        }
        public async Task<IEnumerable<ObjectAddress>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ObjectId == id).OrderBy(x => x.SortOrder).ToListAsync();
        }
        public async Task<IEnumerable<ObjectAddress>?> GetByObjectId(Guid objectId)
        {
            return await DbSet.Where(x => x.ObjectId == objectId).ToListAsync();
        }
    }
}
