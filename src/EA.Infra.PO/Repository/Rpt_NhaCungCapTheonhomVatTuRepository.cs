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
    public class Rpt_NhaCungCapTheoNhomVatTuRepository : IRpt_NhaCungCapTheoNhomVatTuRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Rpt_NhaCungCapTheoNhomVatTu> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public Rpt_NhaCungCapTheoNhomVatTuRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Rpt_NhaCungCapTheoNhomVatTu>();
        }

        public void Add(Rpt_NhaCungCapTheoNhomVatTu item)
        {
            DbSet.Add(item);
        }

        public void Add(IEnumerable<Rpt_NhaCungCapTheoNhomVatTu> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Rpt_NhaCungCapTheoNhomVatTu>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Rpt_NhaCungCapTheoNhomVatTu> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(Rpt_NhaCungCapTheoNhomVatTu item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<Rpt_NhaCungCapTheoNhomVatTu> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(Rpt_NhaCungCapTheoNhomVatTu item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<Rpt_NhaCungCapTheoNhomVatTu> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<Rpt_NhaCungCapTheoNhomVatTu>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.VendorCode.Contains(keyword)
                    || x.VendorName.Contains(keyword)
                    || x.GroupProduct.Contains(keyword)
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<Rpt_NhaCungCapTheoNhomVatTu>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}