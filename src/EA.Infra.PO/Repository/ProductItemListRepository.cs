using EA.Domain.PO.Interfaces;
using EA.Domain.WMS.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq;

namespace EA.Domain.WMS.Interfaces
{
    public class ProductItemListRepository : IProductItemListRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ProductItemList> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ProductItemListRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ProductItemList>();
        }
        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ProductItemList>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ProductItemList> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Add(ProductItemList item)
        {
            DbSet.Add(item);
        }

        public void Add(IEnumerable<ProductItemList> t)
        {
            DbSet.AddRange(t);
        }
        public void Update(ProductItemList item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<ProductItemList> t)
        {
            DbSet.UpdateRange(t);
        }

        public void Remove(ProductItemList item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<ProductItemList> t)
        {
            DbSet.RemoveRange(t);
        }

        public async Task<IEnumerable<ProductItemList>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.PurchaseOrderId == id).OrderBy(x => x.SortOrder).ToListAsync();
        }
    }
}