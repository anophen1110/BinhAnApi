using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace EA.Infra.PO.Repository
{
    public class ImportWarehouseProductRepository : IImportWarehouseProductRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ImportWarehouseProduct> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ImportWarehouseProductRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ImportWarehouseProduct>();
        }

        public void Add(ImportWarehouseProduct ImportWarehouseProduct)
        {
            DbSet.Add(ImportWarehouseProduct);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ImportWarehouseProduct>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ImportWarehouseProduct> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(ImportWarehouseProduct ImportWarehouseProduct)
        {
            DbSet.Remove(ImportWarehouseProduct);
        }

        public void Update(ImportWarehouseProduct ImportWarehouseProduct)
        {
            DbSet.Update(ImportWarehouseProduct);
        }

        public async Task<IEnumerable<ImportWarehouseProduct>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ImportWarehouseId == id || x.PurchaseOrderId == id || x.PurchaseProductId == id).OrderBy(x => x.DisplayOrder).ToListAsync();
        }
        public async Task<IEnumerable<ImportWarehouseProduct>> GetByParentId(Guid id, string reference)
        {
            var query = DbSet.Where(x => x.ImportWarehouseId == id || x.PurchaseOrderId == id || x.PurchaseProductId == id).OrderBy(x => x.DisplayOrder).AsQueryable();
            if (reference.Contains("PurchaseOrder"))
            {
                query = query.Include(x => x.PurchaseProduct).ThenInclude(x => x.PurchaseOrder);
            }
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<ImportWarehouseProduct>> GetByListParentId(List<Guid>? listId)
        {
            if (listId == null)
            {
                return null;
            }
            return await DbSet.Where(x => listId.Contains(x.PurchaseOrderId ?? Guid.Empty)).Include(x => x.PurchaseProduct).ToListAsync();
        }

        public async Task<IEnumerable<ImportWarehouseProduct>> GetByListPurchaseProductId(List<Guid>? listId)
        {
            if (listId == null) return null;
            var result = await DbSet.Where(x => listId.Contains((Guid)x.PurchaseProductId)).Include(x => x.ImportWarehouseReceiptProducts).ThenInclude(x => x.ImportWarehouseReceipt).ToListAsync();
            return result;
        }
        public void Update(IEnumerable<ImportWarehouseProduct> options)
        {
            DbSet.UpdateRange(options);
        }
        public void Add(IEnumerable<ImportWarehouseProduct> options)
        {
            DbSet.AddRange(options);
        }
        public void Remove(IEnumerable<ImportWarehouseProduct> t)
        {
            DbSet.RemoveRange(t);
        }

        public async Task<(IEnumerable<ImportWarehouseProduct>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.PurchaseOrderCode.Contains(keyword) ||
                EF.Functions.Like(x.ProductCode, $"%{keyword}%") ||
                EF.Functions.Like(x.ProductName, $"%{keyword}%") ||
                EF.Functions.Like(x.Origin, $"%{keyword}%") ||
                EF.Functions.Like(x.UnitCode, $"%{keyword}%") ||
                EF.Functions.Like(x.UnitName, $"%{keyword}%"));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.OrderBy(x => x.DisplayOrder).ToListAsync(), totalCount);
        }

    }
}
