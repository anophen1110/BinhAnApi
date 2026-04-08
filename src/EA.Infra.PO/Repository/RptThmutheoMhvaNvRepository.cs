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
    public class RptThmutheoMhvaNvRepository : IRptThmutheoMhvaNvRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptThmutheoMhvaNv> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptThmutheoMhvaNvRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptThmutheoMhvaNv>();
        }

        public void Add(RptThmutheoMhvaNv item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptThmutheoMhvaNv> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptThmutheoMhvaNv>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptThmutheoMhvaNv> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptThmutheoMhvaNv item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptThmutheoMhvaNv> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptThmutheoMhvaNv item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptThmutheoMhvaNv> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<RptThmutheoMhvaNv>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                EF.Functions.Like(x.ProductName, $"%{keyword}%") 
                || x.ProductCode.Contains(keyword) 
                || x.EmployeeName.Contains(keyword)
                || x.EmployeeCode.Contains(keyword)
                || x.UnitCode.Contains(keyword)
                || EF.Functions.Like(x.UnitName, $"%{keyword}%")
                );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<RptThmutheoMhvaNv>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}