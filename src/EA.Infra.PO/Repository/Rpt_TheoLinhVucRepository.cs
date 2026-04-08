using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq;

namespace EA.Domain.PO.Interfaces
{
    public class Rpt_TheoLinhVucRepository : IRpt_TheoLinhVucRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Rpt_TheoLinhVuc> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public Rpt_TheoLinhVucRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Rpt_TheoLinhVuc>();
        }

        public void Add(Rpt_TheoLinhVuc item)
        {
            DbSet.Add(item);
        }

        public void Add(IEnumerable<Rpt_TheoLinhVuc> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Rpt_TheoLinhVuc>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Rpt_TheoLinhVuc> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(Rpt_TheoLinhVuc item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<Rpt_TheoLinhVuc> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(Rpt_TheoLinhVuc item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<Rpt_TheoLinhVuc> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<Rpt_TheoLinhVuc>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.SectorCode.Contains(keyword)
                    || x.SectorName.Contains(keyword)
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<Rpt_TheoLinhVuc>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}