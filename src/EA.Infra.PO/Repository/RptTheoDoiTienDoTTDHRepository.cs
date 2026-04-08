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
    public class RptTheoDoiTienDoTTDHRepository : IRptTheoDoiTienDoTTDHRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptTheoDoiTienDoTTDH> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptTheoDoiTienDoTTDHRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptTheoDoiTienDoTTDH>();
        }

        public void Add(RptTheoDoiTienDoTTDH item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptTheoDoiTienDoTTDH> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptTheoDoiTienDoTTDH>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptTheoDoiTienDoTTDH> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptTheoDoiTienDoTTDH item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptTheoDoiTienDoTTDH> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptTheoDoiTienDoTTDH item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptTheoDoiTienDoTTDH> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<RptTheoDoiTienDoTTDH>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.VendorCode.Contains(keyword) 
                    || EF.Functions.Like(x.VendorName, $"%{keyword}%")
                    || x.PurchaseOrderCode.Contains(keyword)
                    || x.ContractCode.Contains(keyword)
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<RptTheoDoiTienDoTTDH>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}