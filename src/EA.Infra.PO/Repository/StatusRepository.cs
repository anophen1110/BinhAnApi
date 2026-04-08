using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class StatusRepository : IStatusRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Status> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public StatusRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Status>();
        }

        public void Add(Status item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Status>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Status> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(Status item)
        {
            DbSet.Remove(item);
        }

        public void Update(Status item)
        {
            DbSet.Update(item);
        }

    }
}
