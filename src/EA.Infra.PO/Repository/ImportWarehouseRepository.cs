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
    public class ImportWarehouseRepository : IImportWarehouseRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ImportWarehouse> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ImportWarehouseRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ImportWarehouse>();
        }

        public void Add(ImportWarehouse item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ImportWarehouse>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ImportWarehouse> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(ImportWarehouse item)
        {
            DbSet.Remove(item);
        }

        public void Update(ImportWarehouse item)
        {
            DbSet.Update(item);
        }

        public async Task<ImportWarehouse> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));
        }

        public async Task<(IEnumerable<ImportWarehouse>, int)> Filter(string? keyword, Guid? accountId, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) || x.OrderCode.Contains(keyword) || x.AsnCode.Contains(keyword) ||
                EF.Functions.Like(x.WarehouseName, $"%{keyword}%") ||
                EF.Functions.Like(x.VendorName, $"%{keyword}%") ||
                EF.Functions.Like(x.ShippingMethodName, $"%{keyword}%")) ;
            }
            if (accountId != null)
            {
                query = query.Where(x => x.EmployeeId.Equals(accountId));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<ImportWarehouse>> GetListCbx(int? status)
        {
            return await DbSet.Where(x => (x.Status == status || status == null)).ToListAsync();
        }
        public async Task<IEnumerable<ImportWarehouse>> GetByOrderCode(string orderCode)
        {
            return await DbSet.Where(x => x.OrderCode.Contains(orderCode)).ToListAsync();
        }
        public async Task<IEnumerable<ImportWarehouse>> GetByVendor(string code)
        {
            return await DbSet.Where(x => x.VendorCode == code).ToListAsync();
        }
    }
}
