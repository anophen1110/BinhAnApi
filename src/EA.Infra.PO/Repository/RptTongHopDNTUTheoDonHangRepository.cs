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
    public class RptTongHopDNTUTheoDonHangRepository : IRptTongHopDNTUTheoDonHangRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptTongHopDNTUTheoDonHang> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptTongHopDNTUTheoDonHangRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptTongHopDNTUTheoDonHang>();
        }

        public void Add(RptTongHopDNTUTheoDonHang item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptTongHopDNTUTheoDonHang> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptTongHopDNTUTheoDonHang>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptTongHopDNTUTheoDonHang> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptTongHopDNTUTheoDonHang item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptTongHopDNTUTheoDonHang> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptTongHopDNTUTheoDonHang item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptTongHopDNTUTheoDonHang> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<RptTongHopDNTUTheoDonHang>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                    x.VendorCode.Contains(keyword)
                    || EF.Functions.Like(x.VendorName, $"%{keyword}%")
                    || x.PurchaseOrderCode.Contains(keyword)
                    || x.RequestCode.Contains(keyword)
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<RptTongHopDNTUTheoDonHang>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}