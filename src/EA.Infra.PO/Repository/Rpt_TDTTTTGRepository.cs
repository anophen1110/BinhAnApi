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
    public class Rpt_TDTTTTGRepository : IRpt_TDTTTTGRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Rpt_TDTTTTG> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public Rpt_TDTTTTGRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Rpt_TDTTTTG>();
        }

        public void Add(Rpt_TDTTTTG item)
        {
            DbSet.Add(item);
        }

        public void Add(IEnumerable<Rpt_TDTTTTG> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Rpt_TDTTTTG>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Rpt_TDTTTTG> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(Rpt_TDTTTTG item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<Rpt_TDTTTTG> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(Rpt_TDTTTTG item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<Rpt_TDTTTTG> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<Rpt_TDTTTTG>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.VendorCode.Contains(keyword)
                    || x.PurchaseOrderCode.Contains(keyword)
                    || x.VendorCode.Contains(keyword)
                    || x.VendorName.Contains(keyword)
                    || x.ProjectCode.Contains(keyword)
                    || x.ProjectName.Contains(keyword)
                    || x.PurchaseEmployeeCode.Contains(keyword)
                    || x.PurchaseEmployeeName.Contains(keyword)
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<Rpt_TDTTTTG>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}