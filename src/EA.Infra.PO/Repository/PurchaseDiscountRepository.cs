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
    public class PurchaseDiscountRepository : IPurchaseDiscountRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<PurchaseDiscount> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public PurchaseDiscountRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<PurchaseDiscount>();
        }

        public void Add(PurchaseDiscount item)
        {
            DbSet.Add(item);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<PurchaseDiscount>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<PurchaseDiscount> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);
        }

        public void Remove(PurchaseDiscount item)
        {
            DbSet.Remove(item);
        }

        public void Update(PurchaseDiscount item)
        {
            DbSet.Update(item);
        }

        public async Task<PurchaseDiscount> GetByCode(string code)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Code.Equals(code));

        }
        public async Task<IEnumerable<PurchaseDiscount>> GetByOrder(Guid id)
        {
            return await DbSet.Where(x => x.PurchaseOrderId == id).ToListAsync();
        }
        public async Task<IEnumerable<PurchaseDiscount>> GetByOrder(string ordercode, bool? getDetail)
        {
            var query = DbSet.Where(x => x.PurchaseOrderCode == ordercode).AsQueryable();
            if (getDetail == true)
            {
                query = query.Include(x => x.PurchaseDiscountProducts);
            }
            return await query.ToListAsync();
        }
        public async Task<IEnumerable<PurchaseDiscount>> GetByOrder(List<string> ordercode, bool? getDetail)
        {
            var query = DbSet.Where(x => ordercode.Contains(x.PurchaseOrderCode)).AsQueryable();
            if (getDetail == true)
            {
                query = query.Include(x => x.PurchaseDiscountProducts);
            }
            return await query.ToListAsync();
        }
        public async Task<(IEnumerable<PurchaseDiscount>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.Code.Contains(keyword) ||
                EF.Functions.Like(x.CurrencyCode, $"%{keyword}%") ||
                EF.Functions.Like(x.CurrencyName, $"%{keyword}%") ||
                EF.Functions.Like(x.VendorCode, $"%{keyword}%") ||
                EF.Functions.Like(x.VendorName, $"%{keyword}%") ||
                EF.Functions.Like(x.EmployeeCode, $"%{keyword}%") ||
                EF.Functions.Like(x.EmployeeName, $"%{keyword}%") ||
                x.PurchaseOrderCode.Contains(keyword));
            }
            var (filtered, totalCount) = query.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }
        public async Task<IEnumerable<PurchaseDiscountProductPlus>> Filter(Dictionary<string, object> filter)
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
                else if (item.Key.Equals("listCurrency") && item.Value != "")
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
                && (fromDate == null || fromDate <= (DateTime)x.DiscountDate)
                && (toDate == null || toDate >= (DateTime)x.DiscountDate)
                && (status == null || x.Status == status)
            );
            if (notWithOrder == true)
            {
                query = query.Where(x => x.PurchaseOrderId == null);
            }
            var result = query.Include(x => x.PurchaseDiscountProducts)
                .SelectMany(x => 
                    x.PurchaseDiscountProducts
                    .Where(y => listProduct == null || listProduct.Contains(y.ProductId.ToString()))
                    .Select(y => new PurchaseDiscountProductPlus
                    {
                        Id = y.Id,
                        ProductId= y.ProductId,
                        Quantity= y.Quantity,
                        TaxRate= y.TaxRate,
                        UnitCode= y.UnitCode,
                        UnitPrice= y.UnitPrice,
                        UnitType= y.UnitType,
                        VendorId = x.VendorId,
                        EmployeeId= x.EmployeeId,
                        ExchangeRate= x.ExchangeRate
                    })
                );

            return await result.ToListAsync();
        }
    }
}
