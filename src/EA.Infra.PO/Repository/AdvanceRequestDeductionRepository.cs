using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class AdvanceRequestDeductionRepository : IAdvanceRequestDeductionRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<AdvanceRequestDeduction> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public AdvanceRequestDeductionRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<AdvanceRequestDeduction>();
        }

        public void Add(AdvanceRequestDeduction item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<AdvanceRequestDeduction> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<AdvanceRequestDeduction>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<AdvanceRequestDeduction> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }
        public void Remove(AdvanceRequestDeduction item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<AdvanceRequestDeduction> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(AdvanceRequestDeduction item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<AdvanceRequestDeduction> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<AdvanceRequestDeduction>> GetById(List<Guid> listId)
        {
            return await DbSet.Where(x => listId.Contains(x.Id)).ToListAsync();
        }
        public async Task<IEnumerable<AdvanceRequestDeduction>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.AdvanceRequestId == id).OrderBy(x => x.SortOrder).ToListAsync();
        }
        public async Task<(IEnumerable<AdvanceRequestDeduction>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                x.AdvanceRequestCode.Contains(keyword) ||
                x.VoucherNumber.Contains(keyword) ||
                EF.Functions.Like(x.VoucherTypeName, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.Include(x => x.AdvanceRequest).OrderBy(x => x.SortOrder).ToListAsync(), totalCount);
        }

    }
}