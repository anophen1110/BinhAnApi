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
    public class ReturnOrderRepository : IReturnOrderRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<ReturnOrder> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public ReturnOrderRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<ReturnOrder>();
        }

        public void Add(ReturnOrder item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<ReturnOrder>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<ReturnOrder> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(ReturnOrder item)
        {
            DbSet.Remove(item);
        }

        public void Update(ReturnOrder item)
        {
            DbSet.Update(item);
        }

        public async Task<ReturnOrder> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }
        public async Task<(IEnumerable<ReturnOrder>, int)> Filter(string? keyword, Guid? accountId, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) ||
                EF.Functions.Like(x.VendorCode, $"%{keyword}%") ||
                EF.Functions.Like(x.VendorName, $"%{keyword}%") ||
                EF.Functions.Like(x.EmployeeCode, $"%{keyword}%") ||
                EF.Functions.Like(x.EmployeeName, $"%{keyword}%") ||
                EF.Functions.Like(x.CurrencyCode, $"%{keyword}%") ||
                EF.Functions.Like(x.CurrencyName, $"%{keyword}%") ||
                EF.Functions.Like(x.WarehouseCode, $"%{keyword}%") ||
                EF.Functions.Like(x.WarehouseName, $"%{keyword}%"));
            }
            if (accountId != null)
            {
                query = query.Where(x => x.EmployeeId.Equals(accountId));
            }

            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<ReturnOrder>> GetListCbx(int? status)
        {
                return await DbSet.Where(x => x.Status == status).ToListAsync();
        }

        public async Task<IEnumerable<ReturnOrder>> GetByVendor(string code)
        {
                return await DbSet.Where(x => x.VendorCode == code).ToListAsync();
        }
        public async Task<IEnumerable<ReturnOrderProductPlus>> Filter(Dictionary<string, object> filter)
        {
            var query = DbSet.AsQueryable();
            string[]? listCurrency = null;
            string[]? listVendor = null;
            string[]? listProduct = null;
            string[]? listEmp = null;
            DateTime? fromDate = null;
            DateTime? toDate = null;
            int? status = null;
            bool? notWithOrder = false;

            foreach (var item in filter)
            {
                if (item.Key.Equals("listVendor") && item.Value != "")
                {
                    listVendor = ((string)item.Value).Split(",");
                }
                else if(item.Key.Equals("listCurrency") && item.Value != "")
                {
                    listCurrency = ((string)item.Value).Split(",");
                }
                else if (item.Key.Equals("listEmp") && item.Value != "")
                {
                    listEmp = ((string)item.Value).Split(",");
                }
                else if (item.Key.Equals("listProduct") && item.Value != "")
                {
                    listProduct = ((string)item.Value).Split(",");
                }
                else if (item.Key.Equals("fromDate"))
                {
                    fromDate = Convert.ToDateTime(item.Value);
                }
                else if (item.Key.Equals("toDate"))
                {
                    toDate = Convert.ToDateTime(item.Value);
                }
                else if (item.Key.Equals("status"))
                {
                    status = Convert.ToInt32(item.Value);
                }
                else if (item.Key.Equals("notWithOrder"))
                {
                    notWithOrder = Convert.ToBoolean(item.Value);
                }
            }
            query = query.Where(x => (listVendor == null || listVendor.Contains(x.VendorId.ToString()))
                && (listEmp == null || listEmp.Contains(x.EmployeeId.ToString()))
                && (listCurrency == null || listCurrency.Contains(x.CurrencyCode))
                && (fromDate == null || fromDate <= (DateTime)x.ReturnDate)
                && (toDate == null || toDate >= (DateTime)x.ReturnDate)
                && (status == null || x.Status == status)
            );
            if (notWithOrder == true)
            {
                query = query.Where(x => x.OrderCode == null || x.OrderCode == "");
            }
            var result = query.Include(x => x.ReturnOrderProducts)
                .SelectMany(x => 
                    x.ReturnOrderProducts.Where(y => listProduct == null || listProduct.Contains(y.ProductId.ToString()))
                         .Select(y => new ReturnOrderProductPlus
                         {
                             Id = y.Id,
                             ProductId= y.ProductId,
                             QuantityReturn= y.QuantityReturn,
                             TaxRate= y.TaxRate,
                             UnitCode= y.UnitCode,
                             UnitPrice= y.UnitPrice,
                             UnitType= y.UnitType,
                             VendorId = x.VendorId,
                             EmployeeId= x.EmployeeId,
                             ExchangeRate= x.ExchangeRate,
                         })
                );

            return await result.ToListAsync();
        }
    }
}
