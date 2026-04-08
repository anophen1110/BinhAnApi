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
    public class RptTheoDoiMuaHangRepository : IRptTheoDoiMuaHangRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptTheoDoiMuaHang> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptTheoDoiMuaHangRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptTheoDoiMuaHang>();
        }

        public void Add(RptTheoDoiMuaHang item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptTheoDoiMuaHang> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptTheoDoiMuaHang>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptTheoDoiMuaHang> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptTheoDoiMuaHang item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptTheoDoiMuaHang> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptTheoDoiMuaHang item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptTheoDoiMuaHang> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<RptTheoDoiMuaHang>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                    EF.Functions.Like(x.ProductName, $"%{keyword}%") 
                    || x.ProductCode.Contains(keyword)
                    || x.PurchaseOrderCode.Contains(keyword)
                    || x.ContractCode.Contains(keyword)
                    || x.UnitCode.Contains(keyword)
                    || EF.Functions.Like(x.UnitName, $"%{keyword}%")
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<RptTheoDoiMuaHang>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}