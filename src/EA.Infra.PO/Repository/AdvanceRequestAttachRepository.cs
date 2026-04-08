using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class AdvanceRequestAttachRepository : IAdvanceRequestAttachRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<AdvanceRequestAttach> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public AdvanceRequestAttachRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<AdvanceRequestAttach>();
        }

        public void Add(AdvanceRequestAttach item)
        {
            DbSet.Add(item);
        }
        public void Add(IEnumerable<AdvanceRequestAttach> t)
        {
            DbSet.AddRange(t);
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<AdvanceRequestAttach>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<AdvanceRequestAttach> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }
        public void Remove(AdvanceRequestAttach item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<AdvanceRequestAttach> t)
        {
            DbSet.RemoveRange(t);
        }
        public void Update(AdvanceRequestAttach item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<AdvanceRequestAttach> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<AdvanceRequestAttach>> GetById(List<Guid> listId)
        {
            return await DbSet.Where(x => listId.Contains(x.Id)).ToListAsync();
        }
        public async Task<IEnumerable<AdvanceRequestAttach>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.AdvanceRequestId == id).OrderBy(x => x.SortOrder).ToListAsync();
        }
        public async Task<(IEnumerable<AdvanceRequestAttach>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                x.AdvanceRequestCode.Contains(keyword) ||
                x.PurchaseOrderCode.Contains(keyword) ||
                EF.Functions.Like(x.ProductName, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.Include(x => x.AdvanceRequest).OrderBy(x => x.SortOrder).ToListAsync(), totalCount);
        }

    }
}