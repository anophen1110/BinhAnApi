using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;

namespace EA.Domain.PO.Interfaces
{
    public class ReasonImportRepository : IReasonImportRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ReasonImport> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ReasonImportRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ReasonImport>();
        }

        public void Add(ReasonImport ReasonImport)
        {
            DbSet.Add(ReasonImport);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ReasonImport>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ReasonImport> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(ReasonImport ReasonImport)
        {
            DbSet.Remove(ReasonImport);
        }

        public void Update(ReasonImport ReasonImport)
        {
            DbSet.Update(ReasonImport);
        }
        public async Task<(IEnumerable<ReasonImport>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {

                query = query.Where(x => x.Description.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<int> FilterCount(string? keyword, int? status)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Description.Contains(keyword) || EF.Functions.Like(x.Name, $"%{keyword}%"));
            }
            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }
            return await query.CountAsync();
        }

        public async Task<IEnumerable<ReasonImport>> GetListCbx(int? status)
        {
            return await DbSet.Where(x => status == null || x.Status == status).ToListAsync();
        }
    }
}
