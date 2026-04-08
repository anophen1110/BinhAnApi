using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class ReportRepository : IReportRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<Report> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ReportRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<Report>();
        }

        public void Add(Report item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<Report>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<Report> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(Report item)
        {
            DbSet.Remove(item);
        }

        public void Update(Report item)
        {
            DbSet.Update(item);
        }

        public async Task<(IEnumerable<Report>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => EF.Functions.Like(x.Name, $"%{keyword}%") || EF.Functions.Like(x.VendorName, $"%{keyword}%") || x.EmployeePurchaseName.Contains(keyword) || EF.Functions.Like(x.ProductName, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

    }
}
