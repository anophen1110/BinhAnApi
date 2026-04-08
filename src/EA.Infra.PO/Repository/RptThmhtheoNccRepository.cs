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
    public class RptThmhtheoNccRepository : IRptThmhtheoNccRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptThmhtheoNcc> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptThmhtheoNccRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptThmhtheoNcc>();
        }

        public void Add(RptThmhtheoNcc item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptThmhtheoNcc> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptThmhtheoNcc>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptThmhtheoNcc> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptThmhtheoNcc item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptThmhtheoNcc> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptThmhtheoNcc item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptThmhtheoNcc> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<RptThmhtheoNcc>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                    x.VendorCode.Contains(keyword)
                    || x.VendorCode.Contains(keyword)
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<RptThmhtheoNcc>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}