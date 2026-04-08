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
    public class PurchaseDiscountProductRepository : IPurchaseDiscountProductRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseDiscountProduct> DbSet;
        protected readonly DbSet<PurchaseProduct> DbSetPP;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseDiscountProductRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PurchaseDiscountProduct>();
            DbSetPP = Db.Set<PurchaseProduct>();
        }

        public void Add(PurchaseDiscountProduct item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<PurchaseDiscountProduct> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PurchaseDiscountProduct>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PurchaseDiscountProduct> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(PurchaseDiscountProduct item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<PurchaseDiscountProduct> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(PurchaseDiscountProduct item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<PurchaseDiscountProduct> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<PurchaseDiscountProduct>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.PurchaseDiscountId == id || x.PurchaseProductId == id).OrderBy(x => x.DisplayOrder).ToListAsync();
        }
        
        public async Task<IEnumerable<PurchaseDiscountProduct>> GetByListParentId(List<Guid> listId)
        {
            return await DbSet
                .Where(x => listId.Contains((Guid)x.PurchaseDiscountId) || 
                 listId.Contains((Guid)x.PurchaseProductId))
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();
        }

        public async Task<(IEnumerable<PurchaseDiscountProduct>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.PurchaseOrderCode.Contains(keyword) ||
                EF.Functions.Like(x.ProductCode, $"%{keyword}%") ||
                EF.Functions.Like(x.ProductName, $"%{keyword}%") ||
                EF.Functions.Like(x.ReasonDiscount, $"%{keyword}%") ||
                EF.Functions.Like(x.UnitCode, $"%{keyword}%") ||
                EF.Functions.Like(x.UnitName, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.OrderBy(x => x.DisplayOrder).ToListAsync(), totalCount);
        }

    }
}