using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;

namespace EA.Domain.PO.Interfaces
{
    public class ReasonReturnRepository : IReasonReturnRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ReasonReturn> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ReasonReturnRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ReasonReturn>();
        }

        public void Add(ReasonReturn ReasonReturn)
        {
            DbSet.Add(ReasonReturn);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ReasonReturn>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ReasonReturn> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(ReasonReturn ReasonReturn)
        {
            DbSet.Remove(ReasonReturn);
        }

        public void Update(ReasonReturn ReasonReturn)
        {
            DbSet.Update(ReasonReturn);
        }

 
        public async Task<(IEnumerable<ReasonReturn>, int)> Filter(string? keyword, IFopRequest request)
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

        public async Task<IEnumerable<ReasonReturn>> GetListCbx(int? status)
        {
            return await DbSet.Where(x => x.Status == status).ToListAsync();
        }
    }
}
