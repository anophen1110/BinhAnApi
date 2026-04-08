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
    public class Rpt_ChiTietMuaHangTheoNhomVatTuHangHoaRepository : IRpt_ChiTietMuaHangTheoNhomVatTuHangHoaRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public Rpt_ChiTietMuaHangTheoNhomVatTuHangHoaRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa>();
        }

        public void Add(Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa item)
        {
            DbSet.Add(item);
        }

        public void Add(IEnumerable<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa>, int)> Filter(string? keyword, IFopRequest request)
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
        public async Task<IEnumerable<Rpt_ChiTietMuaHangTheoNhomVatTuHangHoa>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}