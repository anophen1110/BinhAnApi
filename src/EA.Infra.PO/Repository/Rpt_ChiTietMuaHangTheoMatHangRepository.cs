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
    public class Rpt_ChiTietMuaHangTheoMatHangRepository : IRpt_ChiTietMuaHangTheoMatHangRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Rpt_ChiTietMuaHangTheoMatHang> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public Rpt_ChiTietMuaHangTheoMatHangRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Rpt_ChiTietMuaHangTheoMatHang>();
        }

        public void Add(Rpt_ChiTietMuaHangTheoMatHang item)
        {
            DbSet.Add(item);
        }

        public void Add(IEnumerable<Rpt_ChiTietMuaHangTheoMatHang> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Rpt_ChiTietMuaHangTheoMatHang>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Rpt_ChiTietMuaHangTheoMatHang> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(Rpt_ChiTietMuaHangTheoMatHang item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<Rpt_ChiTietMuaHangTheoMatHang> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(Rpt_ChiTietMuaHangTheoMatHang item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<Rpt_ChiTietMuaHangTheoMatHang> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<Rpt_ChiTietMuaHangTheoMatHang>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.VendorCode.Contains(keyword)
                    || x.VendorName.Contains(keyword)
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<Rpt_ChiTietMuaHangTheoMatHang>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}