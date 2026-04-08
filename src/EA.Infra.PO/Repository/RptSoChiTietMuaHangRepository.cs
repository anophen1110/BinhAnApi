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
    public class RptSoChiTietMuaHangRepository : IRptSoChiTietMuaHangRepository
    {
        protected readonly SqlCoreContext Db;
        protected readonly DbSet<RptSoChiTietMuaHang> DbSet;
        public IUnitOfWork UnitOfWork => Db;
        public RptSoChiTietMuaHangRepository(SqlCoreContext context)
        {
            Db = context;
            DbSet = Db.Set<RptSoChiTietMuaHang>();
        }

        public void Add(RptSoChiTietMuaHang item)
        {
            DbSet.Add(item);
        }
        
        public void Add(IEnumerable<RptSoChiTietMuaHang> t)
        {
            DbSet.AddRange(t);
        }

        public void Dispose()
        {
            Db.Dispose();
        }

        public async Task<IEnumerable<RptSoChiTietMuaHang>> GetAll()
        {
            return await DbSet.ToListAsync();
        }

        public async Task<RptSoChiTietMuaHang> GetById(Guid id)
        {
            return await DbSet.FindAsync(id);

        }

        public void Remove(RptSoChiTietMuaHang item)
        {
            DbSet.Remove(item);
        }
        public void Remove(IEnumerable<RptSoChiTietMuaHang> t)
        {
            DbSet.RemoveRange(t);
        }

        public void Update(RptSoChiTietMuaHang item)
        {
            DbSet.Update(item);
        }
        public void Update(IEnumerable<RptSoChiTietMuaHang> t)
        {
            DbSet.UpdateRange(t);
        }

        public async Task<(IEnumerable<RptSoChiTietMuaHangPaging>, int)> Filter(string? keyword, IFopRequest request)
        {
            var query = DbSet.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    EF.Functions.Like(x.ProductName, $"%{keyword}%")
                    || x.ProductCode.Contains(keyword)
                    || x.PurchaseOrderCode.Contains(keyword)
                    || x.VendorCode.Contains(keyword)
                    || EF.Functions.Like(x.VendorName, $"%{keyword}%")
                    || x.ContractCode.Contains(keyword)
                    || x.UnitCode.Contains(keyword)
                    || EF.Functions.Like(x.ProductName, $"%{keyword}%")
                    );
            }
            var newq = query.Select(x => new RptSoChiTietMuaHangPaging()
            {
                Id= x.Id,
                ReportId= x.ReportId,
                PurchaseOrderId= x.PurchaseOrderId,
                PurchaseOrderDate= x.PurchaseOrderDate,
                PurchaseOrderCode= x.PurchaseOrderCode,
                ProductName = x.ProductName,
                ProductCode= x.ProductCode,
                ContractCode= x.ContractCode,
                Quantity= x.Quantity,
                UnitPriceExchange =x.UnitPrice,
                DiscountAmount= x.DiscountAmount,
                TaxRate= x.TaxRate,
                UnitCode= x.UnitCode,
                UnitName= x.UnitName,
                UnitPrice= x.UnitPrice,
                VendorCode= x.VendorCode,
                VendorName= x.VendorName,
                ExchangeRate= x.ExchangeRate,
                CurrencyCode = x.CurrencyCode,
                Calculation = x.Calculation,
                ReturnAmount= x.ReturnAmount,
                ReturnAmountExchange= x.ReturnAmountExchange,
                DiscountValue= x.DiscountValue,
                DiscountValueExchange= x.DiscountValueExchange,
                ReturnQuantity= x.ReturnQuantity,
                PurchaseEmployeeCode = x.PurchaseEmployeeCode,
                PurchaseEmployeeName = x.PurchaseEmployeeName,
                DiscountAmountExchange = x.DiscountAmount * Convert.ToDecimal(x.Calculation == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate)),
                Amount = (decimal)(x.Quantity ?? 0) * (x.UnitPrice ?? 0),
                AmountExchange = (decimal)(x.Quantity ?? 0) * (x.UnitPrice ?? 0) * Convert.ToDecimal(x.Calculation == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate)),
                AmountTax = (decimal)(x.Quantity ?? 0) * (x.UnitPrice ?? 0)  * ((decimal)(x.TaxRate ?? 0)) / 100,
                TotalAmount = (decimal)(x.Quantity ?? 0) * (x.UnitPrice ?? 0)  * ((decimal)(x.TaxRate ?? 0)) / 100,
                TotalPurchaseValue = (decimal)(x.Quantity ?? 0) * (x.UnitPrice ?? 0)
                    + ((decimal)(x.Quantity ?? 0) * (x.UnitPrice ?? 0)  * ((decimal)(x.TaxRate ?? 0)) / 100) 
                    - (x.ReturnAmount ?? 0) 
                    - (x.DiscountAmount ?? 0),
                TotalPurchaseValueExchange = (
                        (decimal)(x.Quantity ?? 0) * (x.UnitPrice ?? 0) 
                        + (decimal)(x.Quantity ?? 0) * (x.UnitPrice ?? 0)  * ((decimal)(x.TaxRate ?? 0)) / 100 
                        - (x.ReturnAmount ?? 0) 
                        - (x.DiscountAmount ?? 0)
                    ) * Convert.ToDecimal(x.Calculation == null ? 1 : (x.Calculation == "/" ? 1 / x.ExchangeRate : x.ExchangeRate)),
            });
            var (filtered, totalCount) = newq.ApplyFop(request);
            return (await filtered.ToListAsync(), totalCount);
        }

        public async Task<IEnumerable<RptSoChiTietMuaHang>> GetByParentId(Guid id)
        {
            return await DbSet.Where(x => x.ReportId == id).ToListAsync();
        }
    }
}