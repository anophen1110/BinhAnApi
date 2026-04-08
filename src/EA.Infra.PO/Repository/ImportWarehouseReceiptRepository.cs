using Consul;
using EA.Domain.PO.Models;
using EA.Infra.PO.Context;
using EA.NetDevPack.Data;
using EA.NetDevPack.Exceptions;
using EA.NetDevPack.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EA.Domain.PO.Interfaces
{
    public class ImportWarehouseReceiptRepository : IImportWarehouseReceiptRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ImportWarehouseReceipt> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ImportWarehouseReceiptRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ImportWarehouseReceipt>();
        }

        public void Add(ImportWarehouseReceipt item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ImportWarehouseReceipt>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ImportWarehouseReceipt> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(ImportWarehouseReceipt item)
        {
            DbSet.Remove(item);
        }

        public void Update(ImportWarehouseReceipt item)
        {
            DbSet.Update(item);
        }

        public async Task<ImportWarehouseReceipt> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }
        public async Task<(IEnumerable<ImportWarehouseReceipt>, int)> Filter(Dictionary<string, object> parameters, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            foreach (var param in parameters)
            {
                if (param.Key.Equals("importWarehouseId"))
                {
                    query = query.Where(x => x.ImportWarehouseId == Guid.Parse((string)param.Value));
                } 
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<ImportWarehouseReceipt>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ImportWarehouseId == id).ToListAsync();
        }
    }
}
