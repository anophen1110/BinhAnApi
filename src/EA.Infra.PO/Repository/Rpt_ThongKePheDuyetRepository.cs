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
    public class Rpt_ThongKePheDuyetRepository : IRpt_ThongKePheDuyetRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Rpt_ThongKePheDuyet> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public Rpt_ThongKePheDuyetRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Rpt_ThongKePheDuyet>();
        }

        public void Add(Rpt_ThongKePheDuyet item)
        {
            DbSet.Add(item);
        }

        public void Add(IEnumerable<Rpt_ThongKePheDuyet> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Rpt_ThongKePheDuyet>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Rpt_ThongKePheDuyet> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(Rpt_ThongKePheDuyet item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<Rpt_ThongKePheDuyet> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(Rpt_ThongKePheDuyet item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<Rpt_ThongKePheDuyet> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<(IEnumerable<Rpt_ThongKePheDuyet>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.VendorCode.Contains(keyword)
                    || x.RecordCode.Contains(keyword)
                    || x.VendorCode.Contains(keyword)
                    || x.VendorName.Contains(keyword)
                    || x.ProjectCode.Contains(keyword)
                    || x.ProjectName.Contains(keyword)
                    || x.EmployeeCode.Contains(keyword)
                    || x.EmployeeName.Contains(keyword)
                    );
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<Rpt_ThongKePheDuyet>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}