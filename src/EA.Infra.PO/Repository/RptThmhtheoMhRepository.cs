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
    public class RptThmhtheoMhRepository : IRptThmhtheoMhRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptThmhtheoMh> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptThmhtheoMhRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptThmhtheoMh>();
        }

        public void Add(RptThmhtheoMh item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptThmhtheoMh> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptThmhtheoMh>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptThmhtheoMh> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptThmhtheoMh item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptThmhtheoMh> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptThmhtheoMh item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptThmhtheoMh> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<RptThmhtheoMh>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                    EF.Functions.Like(x.ProductName, $"%{keyword}%")
                    || x.ProductCode.Contains(keyword)
                    || x.UnitCode.Contains(keyword)
                    || EF.Functions.Like(x.UnitName, $"%{keyword}%")
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<RptThmhtheoMh>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}