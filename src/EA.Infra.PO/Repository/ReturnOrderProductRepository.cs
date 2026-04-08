using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class ReturnOrderProductRepository : IReturnOrderProductRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ReturnOrderProduct> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ReturnOrderProductRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ReturnOrderProduct>();
        }

        public void Add(ReturnOrderProduct item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<ReturnOrderProduct> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ReturnOrderProduct>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ReturnOrderProduct> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(ReturnOrderProduct item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<ReturnOrderProduct> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(ReturnOrderProduct item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<ReturnOrderProduct> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<ReturnOrderProduct>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReturnOrderId == id || x.PurchaseProductId == id).ToListAsync();
        }
        public async Task<IEnumerable<ReturnOrderProduct>> GetByListParentId(List<Guid> listId)
        {
            return await DbSet
                .Where(x => listId.Contains((Guid)x.ReturnOrderId) || listId.Contains((Guid)x.PurchaseProductId))
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();
        }

        public async Task<IEnumerable<ReturnOrderProduct>> GetByOrderCode(string code)
        {
            return await DbSet.Where(x => x.PurchaseOrderCode == code).Include(x => x.ReturnOrder).ToListAsync();
        }
        public async Task<IEnumerable<ReturnOrderProduct>> GetByOrderCode(List<string> code)
        {
            return await DbSet.Where(x => code.Contains(x.PurchaseOrderCode)).Include(x => x.ReturnOrder).ToListAsync();
        }
        public async Task<(IEnumerable<ReturnOrderProduct>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.PurchaseOrderCode.Contains(keyword) ||
                EF.Functions.Like(x.ProductCode, $"%{keyword}%") ||
                EF.Functions.Like(x.ProductName, $"%{keyword}%") ||
                EF.Functions.Like(x.UnitCode, $"%{keyword}%") ||
                EF.Functions.Like(x.UnitName, $"%{keyword}%") ||
                EF.Functions.Like(x.ReasonReturnName, $"%{keyword}%"));
            }

            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.OrderBy(x => x.DisplayOrder).ToListAsync(), totalCount);
        }
    }
}