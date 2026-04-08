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
    public class RptThmhtheoMhvaNccRepository : IRptThmhtheoMhvaNccRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptThmhtheoMhvaNcc> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptThmhtheoMhvaNccRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptThmhtheoMhvaNcc>();
        }

        public void Add(RptThmhtheoMhvaNcc item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptThmhtheoMhvaNcc> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptThmhtheoMhvaNcc>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptThmhtheoMhvaNcc> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptThmhtheoMhvaNcc item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptThmhtheoMhvaNcc> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptThmhtheoMhvaNcc item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptThmhtheoMhvaNcc> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<RptThmhtheoMhvaNcc>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                    EF.Functions.Like(x.ProductName, $"%{keyword}%")
                    || x.ProductCode.Contains(keyword)
                    || x.UnitCode.Contains(keyword)
                    || EF.Functions.Like(x.UnitName, $"%{keyword}%")
                    || x.VendorCode.Contains(keyword)
                    || EF.Functions.Like(x.VendorName, $"%{keyword}%")
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<RptThmhtheoMhvaNcc>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}