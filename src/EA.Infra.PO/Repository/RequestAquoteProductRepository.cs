using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class RequestAquoteProductRepository : IRequestAquoteProductRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RequestAquoteProduct> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RequestAquoteProductRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RequestAquoteProduct>();
        }

        public void Add(RequestAquoteProduct item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RequestAquoteProduct> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RequestAquoteProduct>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RequestAquoteProduct> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RequestAquoteProduct item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RequestAquoteProduct> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RequestAquoteProduct item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RequestAquoteProduct> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<RequestAquoteProduct>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.RequestAquoteId == id).ToListAsync();
        }
        public async Task<IEnumerable<RequestAquoteProduct>> GetByListParentId(List<Guid> listId)
        {
            return await DbSet
                .Where(x => listId.Contains((Guid)x.RequestAquoteId))
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();
        }
        public async Task<(IEnumerable<RequestAquoteProduct>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => 
                EF.Functions.Like(x.ProductCode, $"%{keyword}%") ||
                EF.Functions.Like(x.ProductName, $"%{keyword}%") ||
                EF.Functions.Like(x.UnitCode, $"%{keyword}%") ||
                EF.Functions.Like(x.UnitName, $"%{keyword}%"));
            }

            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.OrderBy(x => x.DisplayOrder).ToListAsync(), totalCount);
        }
    }
}