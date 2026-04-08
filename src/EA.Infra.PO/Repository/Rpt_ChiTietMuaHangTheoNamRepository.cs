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
    public class Rpt_ChiTietMuaHangTheoNamRepository : IRpt_ChiTietMuaHangTheoNamRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Rpt_ChiTietMuaHangTheoNam> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public Rpt_ChiTietMuaHangTheoNamRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Rpt_ChiTietMuaHangTheoNam>();
        }

        public void Add(Rpt_ChiTietMuaHangTheoNam item)
        {
            DbSet.Add(item);
        }

        public void Add(IEnumerable<Rpt_ChiTietMuaHangTheoNam> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Rpt_ChiTietMuaHangTheoNam>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Rpt_ChiTietMuaHangTheoNam> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(Rpt_ChiTietMuaHangTheoNam item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<Rpt_ChiTietMuaHangTheoNam> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(Rpt_ChiTietMuaHangTheoNam item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<Rpt_ChiTietMuaHangTheoNam> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<Rpt_ChiTietMuaHangTheoNam>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.SectorCode.Contains(keyword)
                    || EF.Functions.Like(x.SectorName, $"%{keyword}%")
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<Rpt_ChiTietMuaHangTheoNam>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}