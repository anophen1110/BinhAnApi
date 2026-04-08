using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class ImportWarehouseReceiptProductRepository : IImportWarehouseReceiptProductRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ImportWarehouseReceiptProduct> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ImportWarehouseReceiptProductRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ImportWarehouseReceiptProduct>();
        }

        public void Add(ImportWarehouseReceiptProduct item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<ImportWarehouseReceiptProduct> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ImportWarehouseReceiptProduct>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ImportWarehouseReceiptProduct> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(ImportWarehouseReceiptProduct item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<ImportWarehouseReceiptProduct> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(ImportWarehouseReceiptProduct item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<ImportWarehouseReceiptProduct> t)
        {
            DbSet.UpdateRange(t);
        }
        public async Task<IEnumerable<ImportWarehouseReceiptProduct>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ImportWarehouseReceiptId == id).Include(x => x.ImportWarehouseProduct).OrderBy(x => x.DisplayOrder).ToListAsync();
        }
    }
}