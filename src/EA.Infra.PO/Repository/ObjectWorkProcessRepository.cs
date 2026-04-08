using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class ObjectWorkProcessRepository : IObjectWorkProcessRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ObjectWorkProcess> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ObjectWorkProcessRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ObjectWorkProcess>();
        }

        public void Add(ObjectWorkProcess item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<ObjectWorkProcess> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ObjectWorkProcess>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ObjectWorkProcess> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(ObjectWorkProcess item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<ObjectWorkProcess> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(ObjectWorkProcess item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<ObjectWorkProcess> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<ObjectWorkProcess>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ObjectId == id).OrderBy(x=>x.SortOrder).ToListAsync();
        }
    }
}
